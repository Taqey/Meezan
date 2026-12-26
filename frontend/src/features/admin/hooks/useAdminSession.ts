'use client';

import { useCallback, useEffect, useMemo, useState } from 'react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import { adminAuthApi } from '../api/adminAuthApi';
import {
  ADMIN_ROLE_CATALOG,
  type AdminPermission,
  type AdminPermissionsDto,
  type AdminRoleName,
  type AdminSectionId,
} from '../api/adminTypes';

export interface AdminSessionState {
  loading: boolean;
  authenticated: boolean;
  isDemoPreview: boolean;
  error: string | null;
  realRole: AdminRoleName;
  activeRole: AdminRoleName;
  permissions: AdminPermission[];
  canSwitchPreviewRole: boolean;
  login: (email: string, password: string) => Promise<void>;
  enterDemoPreview: (role?: AdminRoleName) => void;
  setPreviewRole: (role: AdminRoleName | null) => void;
  logout: () => void;
  hasPermission: (perm: AdminPermission) => boolean;
  visibleSections: AdminSectionId[];
}

function normalizeRole(role?: string | null): AdminRoleName {
  if (!role) return 'Analyst';
  if (role === 'Admin' || role === 'SuperAdmin') return 'SuperAdmin';
  if (
    role === 'MarketOps' ||
    role === 'SupportCRM' ||
    role === 'ContentEditor' ||
    role === 'Analyst'
  ) {
    return role;
  }
  return 'Analyst';
}

const IS_DEV = process.env.NODE_ENV !== 'production';

export function useAdminSession(): AdminSessionState {
  const [loading, setLoading] = useState(true);
  const [authenticated, setAuthenticated] = useState(false);
  const [isDemoPreview, setIsDemoPreview] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [serverPerms, setServerPerms] = useState<AdminPermissionsDto | null>(null);
  const [previewRole, setPreviewRoleState] = useState<AdminRoleName | null>(null);

  const hydratePermissions = useCallback(async () => {
    setLoading(true);
    setError(null);
    if (!adminAuthApi.hasStoredSession()) {
      setAuthenticated(false);
      setServerPerms(null);
      setLoading(false);
      return;
    }

    try {
      const perms = await adminAuthApi.getMyPermissions();
      setServerPerms(perms);
      setAuthenticated(true);
      setIsDemoPreview(false);
    } catch (err) {
      adminAuthApi.clearSession();
      setAuthenticated(false);
      setServerPerms(null);
      setError(formatApiError(err, 'انتهت جلسة الإدارة، سجّل دخول تاني.', true));
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void hydratePermissions();
  }, [hydratePermissions]);

  const login = useCallback(async (email: string, password: string) => {
    setLoading(true);
    setError(null);
    try {
      await adminAuthApi.login(email, password);
      const perms = await adminAuthApi.getMyPermissions();
      setServerPerms(perms);
      setAuthenticated(true);
      setIsDemoPreview(false);
      setPreviewRoleState(null);
    } catch (err) {
      adminAuthApi.clearSession();
      setAuthenticated(false);
      setServerPerms(null);
      setError(formatApiError(err, 'بيانات الدخول غير صحيحة أو الحساب ليس له صلاحية إدارة.', true));
    } finally {
      setLoading(false);
    }
  }, []);

  const enterDemoPreview = useCallback((role: AdminRoleName = 'SuperAdmin') => {
    if (!IS_DEV) return;
    setError(null);
    setIsDemoPreview(true);
    setAuthenticated(false);
    setPreviewRoleState(role);
  }, []);

  const logout = useCallback(() => {
    adminAuthApi.clearSession();
    setAuthenticated(false);
    setIsDemoPreview(false);
    setServerPerms(null);
    setPreviewRoleState(null);
    setError(null);
  }, []);

  const realRole = useMemo(
    () => normalizeRole(serverPerms?.role),
    [serverPerms?.role]
  );

  const canSwitchPreviewRole =
    (authenticated && realRole === 'SuperAdmin') || (IS_DEV && isDemoPreview);

  const activeRole: AdminRoleName =
    canSwitchPreviewRole && previewRole ? previewRole : realRole;

  const permissions: AdminPermission[] = useMemo(() => {
    if (canSwitchPreviewRole && previewRole) {
      return ADMIN_ROLE_CATALOG[previewRole].permissions;
    }
    if (serverPerms?.permissions && serverPerms.permissions.length > 0) {
      return serverPerms.permissions;
    }
    return ADMIN_ROLE_CATALOG[activeRole].permissions;
  }, [activeRole, canSwitchPreviewRole, previewRole, serverPerms?.permissions]);

  const permissionSet = useMemo(() => new Set<AdminPermission>(permissions), [permissions]);

  const hasPermission = useCallback(
    (perm: AdminPermission) => permissionSet.has(perm),
    [permissionSet]
  );

  const visibleSections = useMemo<AdminSectionId[]>(() => {
    const sections: AdminSectionId[] = ['overview'];
    if (permissionSet.has('jobs.run') || permissionSet.has('audit.read')) {
      sections.push('scraping');
    }
    if (permissionSet.has('users.read') || permissionSet.has('users.manage')) {
      sections.push('users');
    }
    if (permissionSet.has('support.read') || permissionSet.has('support.manage')) {
      sections.push('support');
    }
    if (permissionSet.has('market.write') || activeRole === 'Analyst') {
      sections.push('reference');
    }
    return sections;
  }, [activeRole, permissionSet]);

  const setPreviewRole = useCallback(
    (role: AdminRoleName | null) => {
      if (!canSwitchPreviewRole) return;
      setPreviewRoleState(role);
    },
    [canSwitchPreviewRole]
  );

  return {
    loading,
    authenticated,
    isDemoPreview,
    error,
    realRole,
    activeRole,
    permissions,
    canSwitchPreviewRole,
    login,
    enterDemoPreview,
    setPreviewRole,
    logout,
    hasPermission,
    visibleSections,
  };
}
