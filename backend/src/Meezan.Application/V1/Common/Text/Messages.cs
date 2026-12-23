using System.Globalization;
using System.Resources;

namespace Meezan.Application.V1.Common.Text;

/// <summary>Every sentence the API says, in the language of the request. Messages.resx is Arabic and the default.</summary>
public static class Messages
{
    private static readonly ResourceManager Resources = new(typeof(Messages));

    public static string Done => Get(nameof(Done));
    public static string Saved => Get(nameof(Saved));
    public static string Deleted => Get(nameof(Deleted));
    public static string Undone => Get(nameof(Undone));
    public static string InvalidRequest => Get(nameof(InvalidRequest));
    public static string NotFound => Get(nameof(NotFound));
    public static string ServerError => Get(nameof(ServerError));
    public static string TooManyRequests => Get(nameof(TooManyRequests));
    public static string SignInFirst => Get(nameof(SignInFirst));
    public static string NotAllowed => Get(nameof(NotAllowed));
    public static string ChangedMeanwhile => Get(nameof(ChangedMeanwhile));
    public static string AlreadyExists => Get(nameof(AlreadyExists));
    public static string EmailInvalid => Get(nameof(EmailInvalid));
    public static string PasswordRule => Get(nameof(PasswordRule));
    public static string PasswordNotNew => Get(nameof(PasswordNotNew));
    public static string PasswordWrong => Get(nameof(PasswordWrong));
    public static string LoginFailed => Get(nameof(LoginFailed));
    public static string LockedOut => Get(nameof(LockedOut));
    public static string CodeSent => Get(nameof(CodeSent));
    public static string CodeWrong => Get(nameof(CodeWrong));
    public static string VerifyEmailFirst => Get(nameof(VerifyEmailFirst));
    public static string SessionExpired => Get(nameof(SessionExpired));
    public static string SignedOut => Get(nameof(SignedOut));
    public static string PasswordChanged => Get(nameof(PasswordChanged));
    public static string TwoFactorOn => Get(nameof(TwoFactorOn));
    public static string TwoFactorOff => Get(nameof(TwoFactorOff));
    public static string TwoFactorAlreadyOn => Get(nameof(TwoFactorAlreadyOn));
    public static string TwoFactorNotOn => Get(nameof(TwoFactorNotOn));
    public static string AccountDeleted => Get(nameof(AccountDeleted));
    public static string NameRule => Get(nameof(NameRule));
    public static string BirthYearRule => Get(nameof(BirthYearRule));
    public static string IncomeKindsRule => Get(nameof(IncomeKindsRule));
    public static string DependantsRule => Get(nameof(DependantsRule));
    public static string TermsRequired => Get(nameof(TermsRequired));
    public static string AmountRule => Get(nameof(AmountRule));
    public static string AmountTooBig => Get(nameof(AmountTooBig));
    public static string AmountNotNegative => Get(nameof(AmountNotNegative));
    public static string DateNotFuture => Get(nameof(DateNotFuture));
    public static string DateTooOld => Get(nameof(DateTooOld));
    public static string DayRule => Get(nameof(DayRule));
    public static string NoteRule => Get(nameof(NoteRule));
    public static string ClientIdRule => Get(nameof(ClientIdRule));
    public static string CategoryUnknown => Get(nameof(CategoryUnknown));
    public static string BulkRule => Get(nameof(BulkRule));
    public static string ExpenseSaved => Get(nameof(ExpenseSaved));
    public static string PaymentSaved => Get(nameof(PaymentSaved));
    public static string PaymentStartedMonth => Get(nameof(PaymentStartedMonth));
    public static string PaymentToSavings => Get(nameof(PaymentToSavings));
    public static string PaymentToDebt => Get(nameof(PaymentToDebt));
    public static string PaymentDestinationRule => Get(nameof(PaymentDestinationRule));
    public static string PaymentNoDebt => Get(nameof(PaymentNoDebt));
    public static string PaymentNotLatest => Get(nameof(PaymentNotLatest));
    public static string PageRule => Get(nameof(PageRule));
    public static string RangeRule => Get(nameof(RangeRule));
    public static string PasswordChangedSignIn => Get(nameof(PasswordChangedSignIn));
    public static string CommitmentTermsRule => Get(nameof(CommitmentTermsRule));
    public static string GameyaRule => Get(nameof(GameyaRule));
    public static string CommitmentPaid => Get(nameof(CommitmentPaid));
    public static string CommitmentFinished => Get(nameof(CommitmentFinished));
    public static string CommitmentNotPaid => Get(nameof(CommitmentNotPaid));
    public static string PayoutNotYet => Get(nameof(PayoutNotYet));
    public static string MovedToSavings => Get(nameof(MovedToSavings));
    public static string NothingLeft => Get(nameof(NothingLeft));
    public static string NotEnoughSaved => Get(nameof(NotEnoughSaved));
    public static string Covered => Get(nameof(Covered));
    public static string CannotUndo => Get(nameof(CannotUndo));
    public static string PeriodUnknown => Get(nameof(PeriodUnknown));
    public static string StockUnknown => Get(nameof(StockUnknown));
    public static string FundUnknown => Get(nameof(FundUnknown));
    public static string ChartRangeEmpty => Get(nameof(ChartRangeEmpty));
    public static string SearchRule => Get(nameof(SearchRule));
    public static string MapUnknown => Get(nameof(MapUnknown));
    public static string PurificationRule => Get(nameof(PurificationRule));
    public static string PicksRule => Get(nameof(PicksRule));
    public static string OptimizeRule => Get(nameof(OptimizeRule));
    public static string CapRule => Get(nameof(CapRule));
    public static string AlertRuleMessage => Get(nameof(AlertRuleMessage));
    public static string AlertsRule => Get(nameof(AlertsRule));
    public static string AnswersRule => Get(nameof(AnswersRule));
    public static string AnswerFirst => Get(nameof(AnswerFirst));
    public static string DecisionRule => Get(nameof(DecisionRule));
    public static string MessageRule => Get(nameof(MessageRule));
    public static string MessageSent => Get(nameof(MessageSent));
    public static string ExportRule => Get(nameof(ExportRule));
    public static string NameTooLong => Get(nameof(NameTooLong));
    public static string PlaceRule => Get(nameof(PlaceRule));

    public static string Get(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    /// <summary>Null when there is no such sentence.</summary>
    public static string? Find(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture);
}
