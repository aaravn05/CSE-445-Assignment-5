# Patty Party: CSE 445 Assignments 5 and 6

Online burger ordering web application for CSE 445/598 (Fall 2026), Assignments 5 and 6 (final project).
ASP.NET Web Forms on .NET Framework 4.8 (not ASP.NET Core), WCF services, XML data storage.

**Team Group75. WebStrar site: website75**

| Member | GitHub | WebStrar page | Contribution |
|---|---|---|---|
| Dennis Gibson | codesherpapaul-max | Page1 | 33.3% |
| Aarav Neogy | aaravn05 | Page2 | 33.3% |
| Ruchita Basavaraj Alur | Ruchita-2005 | Page3 | 33.3% |

Page0 is shared: it holds the whole web app for Assignment 6.

---

## 1. Open items

- [x] **WebStrar site number.** Confirmed: **website75**. Servers are up.
- [ ] **Theme.** Not final. Patty Party is the default because it is already built. Switch if Aarav's and Ruchita's A3 services fit a different theme better. Dennis's DLL and cookie work with any theme.
- [ ] **Due dates.** Check Canvas and add them here.
- [ ] **Aarav and Ruchita:** confirm which A3 service you are bringing and which components you are taking (section 3).
- [ ] **Ruchita's GitHub access.** Aarav needs to invite her to this repo.
- [ ] **A6 submitter:** pick one person. Two submissions cost 5 points.

**Assignment 5 deployment rule (from the course announcement):** each member must deploy at least one
service to WebStrar AND point their TryIt page at that live URL. Deploying without integrating still
loses points. The TryIt page itself may stay on localhost for A5, but everything moves to WebStrar for A6.

---

## 2. What is in this repo

```
PattyParty.sln                  Open this in Visual Studio 2022
PattyPartyServices/             WCF services (Dennis), IIS Express port 50501
    Number2Words.svc            SOAP: phone number to vanity words
    WeatherService.svc          REST/JSON: 5-day forecast + delivery outlook
    OrderService.svc            SOAP, stateful: menu, cart, orders (App_Data/orders.xml)
    App_Data/menu.xml, dictionary.txt
PattyPartyTryIt/                The web application, IIS Express port 50502
    Default.aspx                Public Default page: intro, Member/Staff buttons,
                                Service Directory, TryIt sections for every component
    Components/ProfileCookie.cs Cookie component (Dennis)
    Proxies/ServiceProxies.cs   WCF client proxies + REST client
    Member/MemberPage.aspx      Placeholder, built in A6
    Staff/StaffPage.aspx        Placeholder, built in A6
PattyCrypto/                    DLL class library: salted SHA-256 password hashing (Dennis)
PattyParty_Requirement_Document.docx   Assignment 3 write-up (reference only)
```

---

## 3. Work split

Each member builds at least **two** local component types, with at least **one type nobody else uses**, plus at least **one web service**.

| | Dennis Gibson | Aarav Neogy | Ruchita Basavaraj Alur |
|---|---|---|---|
| **Unique local component** | DLL: PattyCrypto password hashing | User control: captcha (image verifier) | Global.asax: Application_Start / Session_Start handlers |
| **Second local component** | Cookie: profile (name, favorite, cart id) | Session state | Session state or cookie |
| **Web service** | Number2Words, Weather5day, OrderService (A3) | His A3 service | Her A3 service |
| **A6 lead** | Login, Signup, Member page, Member.xml | Staff page, Staff.xml, admin add-staff | Default page polish, Service Directory, WebStrar deployment |

Notes:
- OrderService already stores the cart on the server. Session ideas that fit well: keep the logged-in member and current cart id in Session, or a "recently viewed items" list.
- Swap pieces if someone prefers, as long as each person keeps one unique type.

---

## 4. Where each piece is graded

**Assignment 5 (50 pts, individual submission: each of us submits our own parts)**

| Question | What | Points |
|---|---|---|
| Q1a | Default page + Service Directory + a TryIt for each of your components | 10 |
| Q2 | Your 2 local components | 20 |
| Q3 | Your web service, **deployed on WebStrar** (localhost costs 2 pts) | 10 |
| Q4 | Integrated app that uses your components and service | 10 |

**Assignment 6 (50 pts, one team submission, must be deployed or it loses 50%)**

| Question | What | Points |
|---|---|---|
| Q1bc | Member page (signup with captcha, Member.xml, hashed passwords), Staff page (Staff.xml, login TA / Cse445!), Forms auth with login redirect, updated directory | 30 |
| Q4 | Everything integrated: pages, components, services, session/cookie, XML read/write | 20 |

Rubric: full marks need **comments** and all test cases working. No comments drops a question to 90%. Code that does not compile loses 50%.

---

## 5. Status

| Item | Owner | Status |
|---|---|---|
| Shared solution + Default page + Service Directory | Dennis | Done |
| PattyCrypto DLL (HashPassword, VerifyPassword) + TryIt | Dennis | Done |
| ProfileCookie + TryIt + integration with OrderService | Dennis | Done |
| Number2Words, Weather5day, OrderService + TryIt | Dennis | Done (from A3) |
| Captcha user control + TryIt | Aarav | To do |
| Session component + TryIt | Aarav | To do |
| Aarav's web service + TryIt | Aarav | To do |
| Global.asax + TryIt | Ruchita | To do |
| Second component + TryIt | Ruchita | To do |
| Ruchita's web service + TryIt | Ruchita | To do |
| Deploy all services to WebStrar | Everyone | Waiting on server |

---

## 6. Getting started

1. Install Visual Studio 2022 with the **ASP.NET and web development** workload, plus **Windows Communication Foundation** under Individual components.
2. **Git > Clone Repository** and paste the repo URL.
3. Open `PattyParty.sln`.
4. Right-click the Solution > **Configure Startup Projects** > **Multiple startup projects**. Set PattyPartyServices = Start and PattyPartyTryIt = Start.
5. Press **F5**. The Default page opens at `http://localhost:50502/Default.aspx`.

---

## 7. How to add your part

**Git workflow**
1. **Pull** before you start working (Git > Pull).
2. Work on your own branch: `aarav-a5`, `ruchita-a5`, etc.
3. Commit often with clear messages, push, and open a pull request into `main`.
4. Do not commit `bin/`, `obj/`, or `.vs/` (the .gitignore handles this).

**Adding a web service**
- Either add your `.svc` files to `PattyPartyServices`, or add your own WCF project to the solution (Add > Existing Project).
- In `PattyPartyTryIt`, add a service reference (or a proxy in `Proxies/`) and put the endpoint address in `PattyPartyTryIt/Web.config`. Use localhost for now. It changes to the WebStrar URL once we have a site number.

**Adding a local component**
- Code-behind classes go in `PattyPartyTryIt/Components/`. Add them to the project so they appear in the .csproj.
- A user control is a `.ascx` file in `PattyPartyTryIt/Controls/`. Register it on the page with `<%@ Register %>`.
- Global.asax goes in the root of `PattyPartyTryIt`.

**Adding to the Default page**
1. In `Default.aspx`, find your name in the Service Directory table and replace the placeholder row with one row per operation. Columns: Provider, Component type, Operation, Parameters (type), Return type, Description, TryIt link.
2. Add a TryIt section with `id="tryit-yourthing"` so the directory link jumps to it. Copy the style of the existing sections: inputs with sample values, a button, a result label, and a "Test:" hint line.
3. Put the button handlers in `Default.aspx.cs` and the control declarations in `Default.aspx.designer.cs`.
4. Every class and method needs comments.

---

## 8. Test cases (Dennis's components)

**PattyCrypto DLL**
- Hash `Cse445!` > shows `salt:hash`. Hash again > different value (new salt).
- Verify `Cse445!` > Match. Verify `cse445!` > No match.
- Hash an empty password > error message.

**ProfileCookie**
- Save name + favorite > Load shows them. Reload the page > greeting appears, Cart id and Customer name are prefilled.
- OrderService CreateCart > new cart id is saved in the cookie.
- Clear > reload > no greeting, Load finds no cookie.

**Number2Words**
- `18007288972789` > `1-800-PATTY-PARTY`
- `273445` > `CSE445`
- `abc` > error

**Weather5day** (needs internet)
- `85281` > 5 days for Tempe with a delivery outlook
- `12` > error

**OrderService** (in order)
1. GetMenu > 10 items. GetToppings > 11 toppings.
2. CreateCart > cart id filled in.
3. AddToCart item 1, qty 2, `Cheese, Bacon` > $17.48. Item 6 with toppings > rejected. Item 99 > rejected.
4. PlaceOrder zip 90210 > rejected (outside delivery area). Zip 85281 > total $22.97.
5. GetOrder with the returned id > same receipt.

To reset carts and orders, stop the services and delete `PattyPartyServices/App_Data/orders.xml`.

---

## 9. Deployment (WebStrar 2026)

Portal: `http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/portal?asurite=YOURASURITE` (http, not https; sign in with ASURITE)

Our live URL base: `.../sites/website75/PageY/`

**Page slots**

| Slot | Contents |
|---|---|
| Page0 | Whole web app for A6: Default.aspx, Member/, Staff/, bin/, App_Data/, Web.config |
| Page1 | Dennis's services (Number2Words, WeatherService, OrderService) |
| Page2 | Aarav's service |
| Page3 | Ruchita's service |

**Dennis's live service URLs** (after deploying Page1):

```
http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website75/Page1/Number2Words.svc
http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website75/Page1/OrderService.svc
http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website75/Page1/WeatherService.svc
```

Put these in `PattyPartyTryIt/Web.config`, replacing the three `http://localhost:50501` addresses
(one appSettings key for the weather base URL, two client endpoint addresses).

Keeping Default, Member, and Staff in Page0 means Forms authentication works across them. Each PageY is likely a separate app, so a login cookie may not carry between Page folders.

**Rules**
- One zip per Page slot. Files go at the **root** of the zip, with no wrapper folder.
- Page0 must contain Default.aspx.
- Use relative links only (`../Page1/OrderService.svc`). No hardcoded hostnames or site numbers.
- `.svc` files go at the root of their Page folder.
- Leave out `.vs/`, `obj/`, `packages/`, `*.pdb`, `*.user`, `*.suo` to keep zips small.
- If a `.svc` gives "not found", use the sample Web.config from Canvas (the .NET 4.0 settings).

**Test early on the server**
- OrderService writes `App_Data/orders.xml`. Confirm the server allows the write.
- Weather5day calls outside APIs (zippopotam.us, api.weather.gov). Confirm the server allows outbound calls.

---

## 10. Submission

- **A5:** each of us submits our own zip to Canvas with our own parts. The directory table shows the provider for each row.
- **A6:** one person submits the whole solution plus the deployment URL of Page0 Default.aspx. File name: `W_<SiteNumber>_Gibson_Neogy_Alur.zip`. Others may submit a copy to the backup site only.
- Before submitting: download your own zip, unzip it on another machine, and run it. The TA tests on a different machine.
