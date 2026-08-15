const DAY_MS = 86_400_000;
const EXPIRY_WARNING_DAYS = 30;
const LOW_STOCK_THRESHOLD = 10;

export function rowStatusClass(medicine, now = new Date()) {
  const expiry = new Date(`${medicine.expiryDate}T00:00:00`);
  const daysLeft = (expiry - startOfDay(now)) / DAY_MS;
  if (daysLeft < EXPIRY_WARNING_DAYS) return "row-expiring";
  if (medicine.quantity < LOW_STOCK_THRESHOLD) return "row-low-stock";
  return "";
}

export function formatMoney(value) {
  return Number(value).toFixed(2);
}

export function formatDate(value) {
  return String(value).slice(0, 10);
}

export function formatDateTime(value) {
  return new Date(value).toISOString().replace("T", " ").slice(0, 19);
}

function startOfDay(date) {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate());
}
