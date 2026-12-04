const API_URL = '/api';

    function mostrarAlerta(mensagem, tipo = 'success') {
        const alerta = document.getElementById('alerta');
        alerta.className = `alert alert-${tipo}`;
        alerta.textContent = mensagem;
        alerta.classList.remove('d-none');
        setTimeout(() => alerta.classList.add('d-none'), 4000);
    }

    function getHeaders() {
        const token = localStorage.getItem('token');
        return {
            'Content-Type': 'application/json',
            'Authorization': token ? `Bearer ${token}` : ''
        };
    }

    // 1. LOGIN
    document.getElementById('formLogin').addEventListener('submit', async (e) => {
        e.preventDefault();
        const payload = {
            numeroMatricula: document.getElementById('loginMatricula').value,
            senha: document.getElementById('loginSenha').value
        };

        const resp = await fetch(`${API_URL}/Auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        const dados = await resp.json();
        if (!resp.ok) {
            mostrarAlerta(dados.erro || 'Falha no login.', 'danger');
            return;
        }

        localStorage.setItem('token', dados.token);
        localStorage.setItem('usuarioNome', `${dados.nome} (${dados.perfil})`);
        localStorage.setItem('usuarioPerfil', dados.perfil);
        atualizarTela();
    });

    function logout() {
        localStorage.clear();
        atualizarTela();
    }

    function atualizarTela() {
        const token = localStorage.getItem('token');
        if (token) {
            document.getElementById('telaAuth').classList.add('d-none');
            document.getElementById('telaSistema').classList.remove('d-none');
            document.getElementById('infoUsuarioLogado').classList.remove('d-none');
            document.getElementById('nomeLogado').textContent = localStorage.getItem('usuarioNome');
            carregarUsuarios();
        } else {
            document.getElementById('telaAuth').classList.remove('d-none');
            document.getElementById('telaSistema').classList.add('d-none');
            document.getElementById('infoUsuarioLogado').classList.add('d-none');
        }
    }

    // 2. LISTAR (GET)
    async function carregarUsuarios() {
        const perfil = localStorage.getItem('usuarioPerfil');
        const endpoint = perfil === 'Professor' ? `${API_URL}/Matriculas` : `${API_URL}/Matriculas/meus-dados`;

        const resp = await fetch(endpoint, { headers: getHeaders() });
        if (!resp.ok) {
            mostrarAlerta('Erro ao carregar dados ou sessão expirada.', 'danger');
            return;
        }

        const dados = await resp.json();
        const lista = Array.isArray(dados) ? dados : [dados];
        const tbody = document.getElementById('tabelaUsuarios');
        tbody.innerHTML = '';

        lista.forEach(u => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td><strong>${u.numeroMatricula}</strong></td>
                <td>${u.nome}</td>
                <td><span class="badge ${u.vinculo === 'Professor' ? 'bg-primary' : 'bg-info text-dark'}">${u.vinculo}</span></td>
                <td>${u.departamento}</td>
                <td>${(u.disciplinas || []).join(', ')}</td>
                <td class="text-end">
                    <button class="btn btn-sm btn-warning me-1" onclick='prepararEdicao(${JSON.stringify(u)})'>Editar</button>
                    <button class="btn btn-sm btn-danger" onclick="excluirUsuario('${u.numeroMatricula}')">Excluir</button>
                </td>
            `;
            tbody.appendChild(tr);
        });
    }

    // 3. CADASTRAR (POST) E ATUALIZAR (PUT)
    document.getElementById('formUsuario').addEventListener('submit', async (e) => {
        e.preventDefault();
        const emEdicao = document.getElementById('modoEdicao').value === 'true';
        const matricula = document.getElementById('matricula').value;
        const disciplinasTexto = document.getElementById('disciplinas').value;
        const disciplinas = disciplinasTexto ? disciplinasTexto.split(',').map(d => d.trim()).filter(Boolean) : [];

        const body = {
            numeroMatricula: matricula,
            nome: document.getElementById('nome').value,
            senha: document.getElementById('senha').value,
            vinculo: document.getElementById('vinculo').value,
            departamento: document.getElementById('departamento').value,
            disciplinas: disciplinas
        };

        const url = emEdicao ? `${API_URL}/Matriculas/${matricula}` : `${API_URL}/Matriculas`;
        const method = emEdicao ? 'PUT' : 'POST';

        const resp = await fetch(url, {
            method: method,
            headers: getHeaders(),
            body: JSON.stringify(body)
        });

        if (!resp.ok) {
            const erro = await resp.json();
            mostrarAlerta(erro.erro || 'Erro ao salvar (verifique permissões ou campos).', 'danger');
            return;
        }

        mostrarAlerta(emEdicao ? 'Usuário atualizado com sucesso!' : 'Usuário cadastrado com sucesso!');
        resetarFormulario();
        carregarUsuarios();
    });

    function prepararEdicao(usuario) {
        document.getElementById('modoEdicao').value = 'true';
        document.getElementById('tituloForm').textContent = `Editando: ${usuario.numeroMatricula}`;
        document.getElementById('matricula').value = usuario.numeroMatricula;
        document.getElementById('matricula').disabled = true;
        document.getElementById('grupoSenha').classList.add('d-none');
        document.getElementById('nome').value = usuario.nome;
        document.getElementById('vinculo').value = usuario.vinculo;
        document.getElementById('departamento').value = usuario.departamento;
        document.getElementById('disciplinas').value = (usuario.disciplinas || []).join(', ');
        document.getElementById('btnSalvar').textContent = 'Atualizar';
        document.getElementById('btnCancelar').classList.remove('d-none');
    }

    function resetarFormulario() {
        document.getElementById('formUsuario').reset();
        document.getElementById('modoEdicao').value = 'false';
        document.getElementById('tituloForm').textContent = 'Cadastrar Usuário';
        document.getElementById('matricula').disabled = false;
        document.getElementById('grupoSenha').classList.remove('d-none');
        document.getElementById('btnSalvar').textContent = 'Salvar';
        document.getElementById('btnCancelar').classList.add('d-none');
    }

    // 4. EXCLUIR (DELETE)
    async function excluirUsuario(matricula) {
        if (!confirm(`Deseja realmente excluir a matrícula ${matricula}?`)) return;

        const resp = await fetch(`${API_URL}/Matriculas/${matricula}`, {
            method: 'DELETE',
            headers: getHeaders()
        });

        if (!resp.ok) {
            mostrarAlerta('Sem permissão ou erro ao excluir.', 'danger');
            return;
        }

        mostrarAlerta('Matrícula removida com sucesso!');
        carregarUsuarios();
    }

    atualizarTela();