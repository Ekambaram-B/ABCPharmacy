const medicineRows = document.querySelector("#medicine-rows");
const medicineEmpty = document.querySelector("#medicine-empty");
const medicineCount = document.querySelector("#medicine-count");
const saleRows = document.querySelector("#sale-rows");
const saleEmpty = document.querySelector("#sale-empty");
const searchInput = document.querySelector("#search-name");
const addDialog = document.querySelector("#add-dialog");
const saleDialog = document.querySelector("#sale-dialog");
const addForm = document.querySelector("#add-form");
const saleForm = document.querySelector("#sale-form");
const addError = document.querySelector("#add-error");
const saleError = document.querySelector("#sale-error");
const saleSelect = saleForm.querySelector("select[name=medicineId]");

let searchTimer;
let medicinesCache = [];

function money(value) {
  return Number(value).toFixed(2);
}

function daysUntil(expiry) {
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  const date = new Date(`${expiry}T00:00:00`);
  return Math.floor((date - today) / 86400000);
}

function rowClass(medicine) {
  const expiring = daysUntil(medicine.expiryDate) < 30;
  const low = medicine.quantity < 10;
  if (expiring && low) return "both";
  if (expiring) return "expiring";
  if (low) return "low-stock";
  return "";
}

async function api(path, options) {
  const response = await fetch(path, {
    headers: { "Content-Type": "application/json", ...(options?.headers ?? {}) },
    ...options
  });

  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    try {
      const body = await response.json();
      message = body.message
        || Object.values(body.errors ?? {}).flat()[0]
        || message;
    } catch {
      /* keep default */
    }
    throw new Error(message);
  }

  if (response.status === 204) return null;
  return response.json();
}

function renderMedicines(items) {
  medicinesCache = items;
  medicineRows.innerHTML = items.map((m) => `
    <tr class="${rowClass(m)}">
      <td>${escapeHtml(m.fullName)}</td>
      <td>${escapeHtml(m.brand)}</td>
      <td>${escapeHtml(m.expiryDate)}</td>
      <td class="num">${m.quantity}</td>
      <td class="num">${money(m.price)}</td>
      <td><button class="btn ghost" type="button" data-sale="${m.id}">Sell</button></td>
    </tr>
  `).join("");
  medicineEmpty.classList.toggle("hidden", items.length > 0);
  medicineCount.textContent = `${items.length} medicine${items.length === 1 ? "" : "s"}`;
}

function renderSales(items) {
  saleRows.innerHTML = items.map((s) => `
    <tr>
      <td>${escapeHtml(s.soldAt.replace("T", " ").replace("Z", " UTC"))}</td>
      <td>${escapeHtml(s.medicineName)}</td>
      <td class="num">${s.quantitySold}</td>
      <td class="num">${money(s.unitPrice)}</td>
      <td class="num">${money(s.total)}</td>
    </tr>
  `).join("");
  saleEmpty.classList.toggle("hidden", items.length > 0);
}

function escapeHtml(value) {
  return String(value)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;");
}

async function loadMedicines(name = "") {
  const query = name.trim() ? `?name=${encodeURIComponent(name.trim())}` : "";
  renderMedicines(await api(`/api/medicines${query}`));
}

async function loadSales() {
  renderSales(await api("/api/sales"));
}

function showView(name) {
  document.querySelectorAll(".view").forEach((el) => el.classList.add("hidden"));
  document.querySelector(`#view-${name}`).classList.remove("hidden");
  document.querySelectorAll(".nav-btn").forEach((btn) => {
    btn.classList.toggle("is-active", btn.dataset.view === name);
  });
}

function fillSaleOptions(selectedId) {
  saleSelect.innerHTML = medicinesCache
    .map((m) => `<option value="${m.id}">${escapeHtml(m.fullName)} (qty ${m.quantity})</option>`)
    .join("");
  if (selectedId) saleSelect.value = selectedId;
}

function openSale(medicineId) {
  saleError.classList.add("hidden");
  saleForm.reset();
  fillSaleOptions(medicineId);
  saleDialog.showModal();
}

document.querySelectorAll(".nav-btn").forEach((btn) => {
  btn.addEventListener("click", () => showView(btn.dataset.view));
});

searchInput.addEventListener("input", () => {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(() => loadMedicines(searchInput.value), 200);
});

document.querySelector("#open-add").addEventListener("click", () => {
  addError.classList.add("hidden");
  addForm.reset();
  addDialog.showModal();
});

document.querySelector("#cancel-add").addEventListener("click", () => addDialog.close());
document.querySelector("#cancel-sale").addEventListener("click", () => saleDialog.close());
document.querySelector("#open-sale").addEventListener("click", () => openSale());

medicineRows.addEventListener("click", (event) => {
  const id = event.target.dataset.sale;
  if (id) openSale(id);
});

addForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  addError.classList.add("hidden");
  const data = Object.fromEntries(new FormData(addForm));
  try {
    await api("/api/medicines", {
      method: "POST",
      body: JSON.stringify({
        fullName: data.fullName,
        notes: data.notes,
        expiryDate: data.expiryDate,
        quantity: Number(data.quantity),
        price: Number(data.price),
        brand: data.brand
      })
    });
    addDialog.close();
    await loadMedicines(searchInput.value);
  } catch (err) {
    addError.textContent = err.message;
    addError.classList.remove("hidden");
  }
});

saleForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  saleError.classList.add("hidden");
  const data = Object.fromEntries(new FormData(saleForm));
  try {
    await api("/api/sales", {
      method: "POST",
      body: JSON.stringify({
        medicineId: data.medicineId,
        quantity: Number(data.quantity)
      })
    });
    saleDialog.close();
    await Promise.all([loadMedicines(searchInput.value), loadSales()]);
    showView("sales");
  } catch (err) {
    saleError.textContent = err.message;
    saleError.classList.remove("hidden");
  }
});

await Promise.all([loadMedicines(), loadSales()]);
