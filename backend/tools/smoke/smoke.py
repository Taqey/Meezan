"""Real run over HTTP: register, code from the local mail folder, setup, money, limits."""
import json,urllib.request,urllib.error,glob,re,time,uuid,os,sys,datetime
B='http://localhost:5080/api/v1';TK=None
def c(m,p,b=None,lang='ar',h=None):
    r=urllib.request.Request(B+p,method=m,data=None if b is None else json.dumps(b).encode(),headers={'Content-Type':'application/json','Accept-Language':lang,**({'Authorization':'Bearer '+TK} if TK else {}),**(h or {})})
    t=time.time()
    try: x=urllib.request.urlopen(r,timeout=20);raw=x.read();s=x.status
    except urllib.error.HTTPError as e: raw=e.read();s=e.code
    try: j=json.loads(raw)
    except Exception: j=raw[:200]
    return s,(j.get('data',j) if isinstance(j,dict) else j),len(raw),round((time.time()-t)*1000)
def show(n,x): print(f'{n}: {x[0]} {x[2]}B {x[3]}ms',json.dumps(x[1],ensure_ascii=False)[:380])
mail=f'smoke{int(time.time())}@example.test';pw='Local-test-1a'
show('terms',c('GET','/legal/terms'))
show('register',c('POST','/auth/register',dict(email=mail,password=pw,firstName='تجربة',lastName='محلية',birthYear=1995,gender='female',incomeKinds=['freelance'],dependants=0,hasSecondIncome=None,lang='ar',acceptedTermsVersion=1,acceptedPrivacyVersion=1)))
time.sleep(1);f=max(glob.glob('backend/.local/mail/*'),key=os.path.getmtime);code=re.search(r'(?<!\d)(\d{6})(?!\d)',open(f,encoding='utf-8').read())[1]
s=c('POST','/auth/verify-email',dict(email=mail,code=code));print('verify',s[0]);TK=s[1]['accessToken']
show('home new',c('GET','/home'))
show('setup',c('PUT','/money/setup',dict(usualIncome=6000,essentials=3000,noCommitments=True,savingsDone=True)))
today=datetime.date.today().isoformat()
show('pay 6000',c('POST','/money/payments',dict(clientId=str(uuid.uuid4()),kind='job',amount=6000,on=today,leftover='keep')))
cats=c('GET','/money/categories');print('categories',cats[0],cats[2],len(cats[1]));C={x['name']:x['id'] for x in cats[1]}
def ex(a,n,i=None): return c('POST','/money/expenses',dict(clientId=i or str(uuid.uuid4()),amount=a,categoryId=C[n],on=today))
show('200 food',ex(200,'سوبر ماركت'));i=str(uuid.uuid4());show('1700 gifts',ex(1700,'هدايا',i));show('same again',ex(1700,'هدايا',i));show('300 coffee',ex(300,'قهوة'))
show('home',c('GET','/home'));show('usual',c('GET','/money/expenses/usual'));show('en home name',c('GET','/money/categories',lang='en'))
if len(sys.argv)>1:
    for p in sys.argv[1:]: show(p,c('GET',p))

