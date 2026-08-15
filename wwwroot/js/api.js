const jsonHeaders = { "Content-Type": "application/json" };

async function request(url, options) {
  const response = await fetch(url, options);
  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    try {
      const body = await response.json();
      message = body.message || body.title || message;
    } catch {
      /* keep default */
    }
    throw new Error(message);
  }

  if (response.status === 204) return null;
  return response.json();
}

export const api = {
  getMedicines: (name = "") => {
    const query = name.trim() ? `?name=${encodeURIComponent(name.trim())}` : "";
    return request(`/api/medicines${query}`);
  },
  addMedicine: (payload) =>
    request("/api/medicines", { method: "POST", headers: jsonHeaders, body: JSON.stringify(payload) }),
  getSales: () => request("/api/sales"),
  recordSale: (payload) =>
    request("/api/sales", { method: "POST", headers: jsonHeaders, body: JSON.stringify(payload) })
};
