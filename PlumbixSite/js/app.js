/* Plumbix - Web service calls & Shared Helpers */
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

/* Web service: every read and save goes through here */
async function api(method, action, body) {
  const options = { method };
  if (body !== undefined) {
    options.headers = { "Content-Type": "application/json" };
    options.body = JSON.stringify(body);
  }
  let res;
  try {
    res = await fetch("/api/" + action, options);
  } catch (e) {
    throw new Error("אין חיבור לשרת. ודא ש-PlumbixWS פועל.");
  }
  const text = await res.text();
  if (!res.ok) throw new Error(errorText(res.status, text));
  return text ? JSON.parse(text) : null;
}

/* The server answers with a plain message, or with a list of validation errors */
function errorText(status, text) {
  if (status >= 500) return "שגיאה בשרת. נסה שוב.";
  try {
    const data = JSON.parse(text);
    if (typeof data === "string") return data;
    if (data.errors) return Object.values(data.errors).flat().join(" ");
  } catch (e) {
    if (text) return text;
  }
  if (status === 401) return "יש להתחבר מחדש.";
  if (status === 403) return "אין לך הרשאה לפעולה זו.";
  return "הפעולה נכשלה.";
}

/* The lists of the current page. refreshDb() reloads them, loadDb() returns them. */
let pageData = null;
let pageDataAction = "";

async function refreshDb(action) {
  if (action) pageDataAction = action;
  pageData = await api("GET", pageDataAction);
}

function loadDb() {
  return pageData;
}

/* A new request belongs to a manager until an employee is assigned */
function isUnassigned(db, job) {
  const user = db.Users.find(u => u.UserId === job.HandledByUserId);
  return !user || user.Role === "Manager";
}

function fmtDate(value) {
  return String(value || "").slice(0, 10);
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

function isValidPhone(phone) {
  return ISRAELI_PHONE_RE.test(String(phone || "").trim());
}

function statusBadge(s) {
  return `<span class="badge ${STATUS_CLASS[s] || "b-low"}">${esc(STATUS_LABELS[s] || s)}</span>`;
}

function urgencyBadge(u) {
  return `<span class="badge ${URGENCY_CLASS[u] || "b-low"}">${esc(URGENCY_LABELS[u] || u)}</span>`;
}

/* Who is logged in. The server checks the login again on every call. */
let currentUser = null;

async function loadSession() {
  try {
    currentUser = await api("GET", "Guest/GetCurrentUser");
  } catch (e) {
    currentUser = null;
  }
}

function getSession() {
  return currentUser;
}

async function logout() {
  try {
    await api("POST", "Guest/Logout");
    location.href = "index.html";
  } catch (e) {
    alert(e.message);
  }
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
