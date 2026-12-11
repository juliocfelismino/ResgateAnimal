const API = "/api";

// ---------- Animais ----------
async function carregarAnimais() {
  const resp = await fetch(`${API}/animais`);
  const animais = await resp.json();
  const grid = document.getElementById("lista-animais");

  grid.innerHTML = animais.map(a => `
    <article class="card">
      <div class="foto">
        ${a.fotoUrl
          ? `<img src="${a.fotoUrl}" alt="Foto de ${a.nome}">`
          : `<span class="sem-foto">Foto de ${a.nome}</span>`}
      </div>
      <div class="card-corpo">
        <h3>${a.nome}</h3>
        <p class="tags">${a.especie} · ${a.idade} · Porte ${a.porte}</p>
        <p>${a.descricao}</p>
        <span class="status ${a.adotado ? "adotado" : ""}">
          ${a.adotado ? "Adotado" : "Disponível"}
        </span>
      </div>
    </article>
  `).join("");
}

// ---------- Comentários ----------
const form = document.getElementById("form-comentario");
const lista = document.getElementById("lista-comentarios");
const campoId = document.getElementById("comentario-id");
const campoAutor = document.getElementById("autor");
const campoTexto = document.getElementById("texto");
const btnEnviar = document.getElementById("btn-enviar");
const btnCancelar = document.getElementById("btn-cancelar");

async function carregarComentarios() {
  const resp = await fetch(`${API}/comentarios`);
  const comentarios = await resp.json();

  if (comentarios.length === 0) {
    lista.innerHTML = `<p class="vazio">Nenhum comentário ainda. Seja o primeiro!</p>`;
    return;
  }

  lista.innerHTML = comentarios.map(c => `
    <article class="comentario">
      <header>
        <strong>${escapar(c.autor)}</strong>
        <small>${new Date(c.criadoEm).toLocaleString("pt-BR")}
          ${c.editadoEm ? " · editado" : ""}</small>
      </header>
      <p>${escapar(c.texto)}</p>
      <div class="acoes">
        <button onclick="editarComentario(${c.id})">Editar</button>
        <button class="perigo" onclick="excluirComentario(${c.id})">Excluir</button>
      </div>
    </article>
  `).join("");
}

// POST ou PUT
form.addEventListener("submit", async (e) => {
  e.preventDefault();

  const id = campoId.value;
  const dados = { autor: campoAutor.value.trim(), texto: campoTexto.value.trim() };

  const url = id ? `${API}/comentarios/${id}` : `${API}/comentarios`;
  const metodo = id ? "PUT" : "POST";

  const resp = await fetch(url, {
    method: metodo,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(dados)
  });

  if (!resp.ok) {
    alert("Não foi possível salvar o comentário.");
    return;
  }

  limparFormulario();
  carregarComentarios();
});

async function editarComentario(id) {
  const resp = await fetch(`${API}/comentarios/${id}`);
  const c = await resp.json();

  campoId.value = c.id;
  campoAutor.value = c.autor;
  campoTexto.value = c.texto;
  btnEnviar.textContent = "Salvar alterações";
  btnCancelar.hidden = false;
  campoTexto.focus();
}

async function excluirComentario(id) {
  if (!confirm("Excluir este comentário?")) return;

  const resp = await fetch(`${API}/comentarios/${id}`, { method: "DELETE" });
  if (!resp.ok) {
    alert("Não foi possível excluir.");
    return;
  }
  carregarComentarios();
}

btnCancelar.addEventListener("click", limparFormulario);

function limparFormulario() {
  form.reset();
  campoId.value = "";
  btnEnviar.textContent = "Publicar";
  btnCancelar.hidden = true;
}

function escapar(txt) {
  const div = document.createElement("div");
  div.textContent = txt;
  return div.innerHTML;
}

// ---------- Inicialização ----------
carregarAnimais();
carregarComentarios();
