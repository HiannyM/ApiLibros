// ── Utilidad central: wrapper de fetch ──────────────────
const BASE_URL = 'https://localhost:7000/api';

async function apiFetch(endpoint, options = {}) {
    const defaults = {
        headers: { 'Content-Type': 'application/json' }
    };
    const config = {
        ...defaults, ...options,
        headers: { ...defaults.headers, ...options.headers }
    };

    const res = await fetch(`${BASE_URL}${endpoint}`, config);

    if (!res.ok) {
        const err = await res.json().catch(() => ({}));
        throw new Error(err.message ?? `HTTP ${res.status}`);
    }

    // 204 No Content: no hay cuerpo
    if (res.status === 204) return null;
    return res.json();
}

// ── GET: obtener todos los Libros ────────────────────
async function obtenerLibro() {
    const Libros = await apiFetch('/Libros');
    console.log(Libros);
    return Libros;
}

// ── GET: obtener uno por ID ──────────────────────────────
async function obtenerLibro(id) {
    return await apiFetch(`/Libros/${id}`);
}

// ── POST: crear Libro ─────────────────────────────────
async function crearLibro(datos) {
    return await apiFetch('/Libros', {
        method: 'POST',
        body: JSON.stringify(datos)
    });
}

// ── PUT: actualizar Libro ─────────────────────────────
async function actualizarLibro(id, datos) {
    return await apiFetch(`/Libros/${id}`, {
        method: 'PUT',
        body: JSON.stringify(datos)
    });
}

// ── DELETE: eliminar Libro ────────────────────────────
async function eliminarLibro(id) {
    return await apiFetch(`/Libros/${id}`, { method: 'DELETE' });
}