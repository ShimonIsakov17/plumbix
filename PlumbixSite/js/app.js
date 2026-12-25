/* Plumbix - Mock Database (localStorage) & Shared Helpers */
const DB_KEY = "plumbix_short_db_v1";
const SESSION_KEY = "plumbix_short_session_v1";
const STANDARD_CALLOUT_FEE = 150;
const ISRAELI_PHONE_RE = /^0\d{1,2}-?\d{7}$/;

const STATUS_LABELS = {
  "New": "חדשה",
  "Waiting for Parts": "ממתינה לחלקים",
  "In Progress": "בטיפול",
  "Completed": "הושלמה"
};
const STATUS_CLASS = {
  "New": "b-new",
  "Waiting for Parts": "b-wait",
  "In Progress": "b-prog",
  "Completed": "b-done"
};
const URGENCY_LABELS = {
  "Low": "נמוכה",
  "Medium": "בינונית",
  "High": "גבוהה",
  "Urgent": "דחופה"
};
const URGENCY_CLASS = {
  "Low": "b-low",
  "Medium": "b-med",
  "High": "b-high",
  "Urgent": "b-urgent"
};
const PART_STATUS_LABELS = {
  "Not Ordered": "לא הוזמן",
  "Ordered": "הוזמן",
  "Received": "התקבל"
};
const PAYMENT_TYPE_LABELS = {
  "Arrival Fee": "דמי הגעה",
  "Advance": "מקדמה",
  "Final Payment": "תשלום סופי"
};
const ROLE_LABELS = {
  "Manager": "מנהל",
  "Employee": "עובד"
};

function createInitialDb() {
  return {
    Users: [
      { UserId: 1, FullName: "דן כהן", Phone: "050-1234561", Email: "dan@plumbix.co.il", PasswordHash: "demo-123456", Role: "Manager" },
      { UserId: 2, FullName: "נועה לוי", Phone: "052-1111112", Email: "noa@plumbix.co.il", PasswordHash: "demo-123456", Role: "Employee" },
      { UserId: 3, FullName: "יוסי מזרחי", Phone: "054-2222223", Email: "yossi@plumbix.co.il", PasswordHash: "demo-123456", Role: "Employee" }
    ],
    Clients: [
      { ClientId: 1, FirstName: "אבי", LastName: "ישראלי", Phone: "050-3333331", Address: "הרצל 15, תל אביב" },
      { ClientId: 2, FirstName: "מיכל", LastName: "אברהם", Phone: "052-4444442", Address: "ויצמן 8, רמלה" },
      { ClientId: 3, FirstName: "רונן", LastName: "גולן", Phone: "054-5555553", Address: "הבנים 2, ראשון לציון" },
      { ClientId: 4, FirstName: "שרה", LastName: "דוידוב", Phone: "053-6666664", Address: "העצמאות 40, חולון" }
    ],
    ServiceTypes: [
      { ServiceTypeId: 1, Name: "סתימות וביוב", Description: "פתיחת סתימות בכיור, שירותים וצנרת ביוב." },
      { ServiceTypeId: 2, Name: "נזילות וצנרת", Description: "איתור ותיקון נזילות ופיצוצי צנרת מים." },
      { ServiceTypeId: 3, Name: "אביזרי מטבח ואמבטיה", Description: "התקנת ברזים, סיפונים, ניאגרות וכלים סניטריים." },
      { ServiceTypeId: 4, Name: "דודי מים חמים", Description: "תיקון והתקנת דודי שמש וחשמל והחלפת פלאנג'." }
    ],
    Jobs: [
      { JobId: 1, ClientId: 1, HandledByUserId: 2, ServiceTypeId: 1, Description: "סתימה רצינית בכיור המטבח", JobAddress: "הרצל 15, תל אביב", Urgency: "High", Price: 350, RequestDate: "2026-12-18", Status: "Completed" },
      { JobId: 2, ClientId: 2, HandledByUserId: 3, ServiceTypeId: 2, Description: "רטיבות בקיר חדר האמבטיה", JobAddress: "ויצמן 8, רמלה", Urgency: "Medium", Price: 1200, RequestDate: "2026-12-20", Status: "In Progress" },
      { JobId: 3, ClientId: 3, HandledByUserId: 2, ServiceTypeId: 3, Description: "התקנת ברז נשלף חדש במטבח", JobAddress: "הבנים 2, ראשון לציון", Urgency: "Low", Price: 250, RequestDate: "2026-12-21", Status: "Completed" },
      { JobId: 4, ClientId: 4, HandledByUserId: 2, ServiceTypeId: 4, Description: "אין מים חמים — חשד לפלאנג' תקול", JobAddress: "העצמאות 40, חולון", Urgency: "Urgent", Price: 650, RequestDate: "2026-12-23", Status: "Waiting for Parts" },
      { JobId: 5, ClientId: 1, HandledByUserId: null, ServiceTypeId: 1, Description: "זרימה איטית והצפה קלה במקלחת", JobAddress: "הרצל 15, תל אביב", Urgency: "Medium", Price: null, RequestDate: "2026-12-25", Status: "New" }
    ],
    Suppliers: [
      { SupplierId: 1, Name: "צנרת המרכז", Phone: "03-9999991" },
      { SupplierId: 2, Name: "סניטריה ודודים פלוס", Phone: "03-8888882" }
    ],
    Parts: [
      { PartId: 1, SupplierId: 1, Name: "צינור PVC 50 מ\"מ", PartType: "צנרת", Unit: "מטר" },
      { PartId: 2, SupplierId: 1, Name: "סיפון שרשורי לכיור", PartType: "אביזרים", Unit: "יחידה" },
      { PartId: 3, SupplierId: 2, Name: "ברז מטבח נשלף כרום", PartType: "כלים סניטריים", Unit: "יחידה" },
      { PartId: 4, SupplierId: 2, Name: "פלאנג' לדוד שמש", PartType: "חימום", Unit: "יחידה" }
    ],
    JobParts: [
      { JobId: 2, PartId: 1, Quantity: 2, PartStatus: "Received" },
      { JobId: 3, PartId: 3, Quantity: 1, PartStatus: "Received" },
      { JobId: 4, PartId: 4, Quantity: 1, PartStatus: "Ordered" }
    ],
    Payments: [
      { PaymentId: 1, JobId: 1, Amount: 150, PaymentDate: "2026-12-18", PaymentType: "Arrival Fee" },
      { PaymentId: 2, JobId: 1, Amount: 200, PaymentDate: "2026-12-18", PaymentType: "Final Payment" },
      { PaymentId: 3, JobId: 2, Amount: 150, PaymentDate: "2026-12-20", PaymentType: "Arrival Fee" },
      { PaymentId: 4, JobId: 2, Amount: 350, PaymentDate: "2026-12-21", PaymentType: "Advance" },
      { PaymentId: 5, JobId: 3, Amount: 250, PaymentDate: "2026-12-21", PaymentType: "Final Payment" },
      { PaymentId: 6, JobId: 4, Amount: 150, PaymentDate: "2026-12-23", PaymentType: "Arrival Fee" }
    ]
  };
}

function loadDb() {
  try {
    const raw = localStorage.getItem(DB_KEY);
    if (raw) return JSON.parse(raw);
  } catch (e) {}
  const init = createInitialDb();
  saveDb(init);
  return init;
}

function saveDb(db) {
  localStorage.setItem(DB_KEY, JSON.stringify(db));
}

function resetDb() {
  if (!confirm("לאפס את כל נתוני הדמו למצב ההתחלתי?")) return;
  saveDb(createInitialDb());
  location.reload();
}

function nextId(list, key) {
  return list.reduce((max, item) => Math.max(max, Number(item[key]) || 0), 0) + 1;
}

function todayISO() {
  return new Date().toISOString().slice(0, 10);
}

function esc(str) {
  return String(str ?? "")
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;")
    .replace(/'/g, "&#39;");
}

function fmtMoney(n) {
  if (n === null || n === undefined || Number.isNaN(Number(n))) return "לא תומחר";
  return Number(n).toLocaleString("he-IL") + " ₪";
}

function normalizePhone(phone) {
  return String(phone || "").replace(/\D/g, "");
}

function isValidPhone(phone) {
  return ISRAELI_PHONE_RE.test(String(phone || "").trim());
}

function statusBadge(s) {
  return `<span class="badge ${STATUS_CLASS[s] || "b-low"}">${esc(STATUS_LABELS[s] || s)}</span>`;
}

function urgencyBadge(u) {
  return `<span class="badge ${URGENCY_CLASS[u] || "b-low"}">${esc(URGENCY_LABELS[u] || u)}</span>`;
}

/* Session helpers (demo client-side only) */
function getSession() {
  try {
    const raw = localStorage.getItem(SESSION_KEY);
    return raw ? JSON.parse(raw) : null;
  } catch (e) {
    return null;
  }
}

function setSession(user) {
  const safe = { UserId: user.UserId, FullName: user.FullName, Email: user.Email, Role: user.Role };
  localStorage.setItem(SESSION_KEY, JSON.stringify(safe));
}

function logout() {
  localStorage.removeItem(SESSION_KEY);
  location.href = "index.html";
}

function requireRole(allowedRoles, targetId) {
  const session = getSession();
  const root = document.getElementById(targetId || "app-content");
  if (!session) {
    if (root) {
      root.innerHTML = `<div class="container"><div class="card mt-1"><div class="alert alert-warn">יש להתחבר כדי לצפות בעמוד זה.</div><a class="btn btn-primary" href="login.html">מעבר להתחברות</a></div></div>`;
    }
    return null;
  }
  if (!allowedRoles.includes(session.Role)) {
    if (root) {
      const back = session.Role === "Employee" ? "employee.html" : "index.html";
      root.innerHTML = `<div class="container"><div class="card mt-1"><div class="alert alert-err">אין לך הרשאה לגשת לעמוד זה (${esc(ROLE_LABELS[session.Role] || session.Role)}).</div><a class="btn btn-navy" href="${back}">חזרה לאזור שלך</a></div></div>`;
    }
    return null;
  }
  return session;
}

/* Financial calculation helpers (used in admin.html only) */
function getJobFinancials(db, job) {
  const payments = db.Payments.filter(p => p.JobId === job.JobId);
  const totalPaid = payments.reduce((sum, p) => sum + Number(p.Amount || 0), 0);
  const hasPrice = job.Price !== null && job.Price !== undefined && job.Price !== "";
  const price = hasPrice ? Number(job.Price) : null;
  const arrivalCredit = hasPrice
    ? payments.filter(p => p.PaymentType === "Arrival Fee").reduce((sum, p) => sum + Number(p.Amount || 0), 0)
    : 0;
  const balance = hasPrice ? price - totalPaid : null;
  return { payments, totalPaid, price, arrivalCredit, balance };
}

/* Shared Navbar & Footer */
function renderChrome(activePage) {
  const session = getSession();
  const nav = document.getElementById("navbar");
  if (nav) {
    const links = [`<a href="index.html" class="${activePage === "home" ? "active" : ""}">דף הבית</a>`];
    if (session) {
      if (session.Role === "Manager") {
        links.push(`<a href="admin.html" class="${activePage === "admin" ? "active" : ""}">ניהול ראשי</a>`);
      }
      links.push(`<a href="employee.html" class="${activePage === "employee" ? "active" : ""}">קריאות וחלקים</a>`);
      links.push(`<span class="nav-user">שלום, ${esc(session.FullName)} (${esc(ROLE_LABELS[session.Role] || session.Role)})</span>`);
      links.push(`<button type="button" onclick="logout()">התנתק</button>`);
    } else {
      links.push(`<a href="index.html#request">הזמן שירות</a>`);
      links.push(`<a href="login.html" class="${activePage === "login" ? "active" : ""}">כניסת צוות</a>`);
    }
    nav.innerHTML = `
      <div class="container">
        <a class="brand" href="index.html">
          <span class="brand-dot">P</span>
          <span>Plumbix</span>
        </a>
        <div class="nav-links">${links.join("")}</div>
      </div>`;
  }
  const footer = document.getElementById("footer");
  if (footer) {
    footer.innerHTML = `
      <div class="container">
        <span>Plumbix — שירותי אינסטלציה | א'–ה' 08:00–18:00, ו' 08:00–13:00 | דמי הגעה: ${STANDARD_CALLOUT_FEE} ₪ (מקוזזים ממחיר העבודה)</span>
        <button type="button" onclick="resetDb()">איפוס נתוני דמו</button>
      </div>`;
  }
}

function showMsg(elId, type, text) {
  const el = document.getElementById(elId);
  if (!el) return;
  if (!text) { el.innerHTML = ""; return; }
  el.innerHTML = `<div class="alert alert-${type}">${esc(text)}</div>`;
}

function openModal(id) { document.getElementById(id)?.classList.add("open"); }
function closeModal(id) { document.getElementById(id)?.classList.remove("open"); }
