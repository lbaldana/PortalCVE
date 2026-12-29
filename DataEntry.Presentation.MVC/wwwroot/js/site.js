//// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
//// for details on configuring this project to bundle and minify static web assets.

//// Write your JavaScript code.
//document.addEventListener('DOMContentLoaded', () => {
//    document.querySelectorAll('select.searchable-select').forEach(originalSelect => {
//        // Esconde o select original
//        originalSelect.style.display = 'none';

//        // Cria wrapper
//        const wrapper = document.createElement('div');
//        wrapper.className = 'custom-select-wrapper';

//        // Cria input para busca
//        const input = document.createElement('input');
//        input.type = 'text';
//        input.className = 'custom-select-input';
//        input.placeholder = 'Buscar...';

//        // Cria container de opções
//        const optionsContainer = document.createElement('div');
//        optionsContainer.className = 'custom-select-options';

//        // Preenche opções
//        function renderOptions(filter = '') {
//            optionsContainer.innerHTML = '';
//            const filterLower = filter.toLowerCase();
//            Array.from(originalSelect.options).forEach(option => {
//                if (option.text.toLowerCase().includes(filterLower)) {
//                    const optionDiv = document.createElement('div');
//                    optionDiv.textContent = option.text;
//                    optionDiv.dataset.value = option.value;
//                    optionDiv.addEventListener('click', () => {
//                        originalSelect.value = option.value;
//                        input.value = option.text;
//                        optionsContainer.style.display = 'none';
//                        originalSelect.dispatchEvent(new Event('change'));
//                    });
//                    optionsContainer.appendChild(optionDiv);
//                }
//            });
//        }

//        // Inicializa opções
//        renderOptions();

//        // Preenche input com valor selecionado no início
//        if (originalSelect.selectedIndex >= 0) {
//            input.value = originalSelect.options[originalSelect.selectedIndex].text;
//        }

//        // Exibe opções ao focar no input
//        input.addEventListener('focus', () => {
//            optionsContainer.style.display = 'block';
//        });

//        // Filtra opções ao digitar
//        input.addEventListener('input', () => {
//            renderOptions(input.value);
//            optionsContainer.style.display = 'block';
//        });

//        // Fecha lista ao clicar fora
//        document.addEventListener('click', (e) => {
//            if (!wrapper.contains(e.target)) {
//                optionsContainer.style.display = 'none';
//                // Atualiza input para refletir valor selecionado
//                const selIndex = originalSelect.selectedIndex;
//                input.value = selIndex >= 0 ? originalSelect.options[selIndex].text : '';
//            }
//        });

//        // Monta DOM
//        wrapper.appendChild(input);
//        wrapper.appendChild(optionsContainer);
//        originalSelect.parentNode.insertBefore(wrapper, originalSelect.nextSibling);
//    });
//});

document.addEventListener('DOMContentLoaded', function () {
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.forEach(function (tooltipTriggerEl) {
        new bootstrap.Tooltip(tooltipTriggerEl);
    });
});
function showLoading() {
    const overlay = document.getElementById("loadingOverlay");
    overlay.classList.remove("d-none");
    overlay.classList.add("d-flex");
}

function hideLoading() {
    const overlay = document.getElementById("loadingOverlay");
    overlay.classList.remove("d-flex");
    overlay.classList.add("d-none");
}

function getAntiForgeryTokenFromCookie() {
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    return token;
}

function isValidCPF(cpf) {
    // Remove tudo que não for número
    const cleaned = cpf.replace(/\D/g, '');

    // Caso 1: CPF completo → validar normalmente
    if (cleaned.length === 11) {
        return validateCPF(cleaned);
    }

    // Caso 2: CPF incompleto com '*'
    if (cpf.includes('*')) {
        // Conta quantos dígitos numéricos existem
        const digitsVisible = (cpf.match(/\d/g) || []).length;

        // Regras: considera válido se houver pelo menos 6 dígitos visíveis
        return digitsVisible >= 6;
    }

    // Caso 3: inválido
    return false;
}

// Validação normal de CPF (com 11 dígitos)
function validateCPF(cpf) {
    if (/^(\d)\1+$/.test(cpf)) return false; // todos iguais

    let sum = 0;
    for (let i = 0; i < 9; i++) sum += parseInt(cpf.charAt(i)) * (10 - i);
    let rest = (sum * 10) % 11;
    if (rest === 10 || rest === 11) rest = 0;
    if (rest !== parseInt(cpf.charAt(9))) return false;

    sum = 0;
    for (let i = 0; i < 10; i++) sum += parseInt(cpf.charAt(i)) * (11 - i);
    rest = (sum * 10) % 11;
    if (rest === 10 || rest === 11) rest = 0;
    return rest === parseInt(cpf.charAt(10));
}



window.alert = function (message) {
    Swal.fire({
        text: message,
        icon: 'info',
        confirmButtonText: 'OK',
        customClass: {
            popup: 'swal2-custom-popup' // opcional para customização
        }
    });
};



    window.confirmAwait = function(message) {
    return Swal.fire({
        title: message,
    icon: 'question',
    showCancelButton: true,
    confirmButtonText: 'OK',
        cancelButtonText: 'Cancelar',
      customClass: {
            popup: 'swal-custom-font'
        }
    }).then(result => result.isConfirmed);
  };




function validarCNPJ(cnpj) {
    // Remove caracteres não numéricos
    cnpj = cnpj.replace(/[^\d]+/g, '');

    if (cnpj.length !== 14) return false;

    // Elimina CNPJs com todos os dígitos iguais
    if (/^(\d)\1{13}$/.test(cnpj)) return false;

    const calcDigito = (cnpj, posicoes) => {
        let soma = 0;
        let peso = posicoes.length;

        for (let i = 0; i < posicoes.length; i++) {
            soma += parseInt(cnpj.charAt(i)) * posicoes[i];
        }

        const resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    };

    const primeiroPeso = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    const segundoPeso = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    const digito1 = calcDigito(cnpj, primeiroPeso);
    const digito2 = calcDigito(cnpj + digito1, segundoPeso);

    return cnpj.endsWith(`${digito1}${digito2}`);
}

function validarCNPJAlfanumerico(cnpj) {

    let v = cnpj.replace(/[^a-zA-Z0-9]/g, '').toUpperCase();

    if (v.length !== 14) return false;

    const toNum = (c) => {
        const code = c.charCodeAt(0);

        if (code >= 48 && code <= 57) return code - 48; // 0-9
        if (code >= 65 && code <= 90) return code - 48; // A-Z

        return 0;
    };

    const calcDV = (base, pesos) => {
        let soma = 0;

        for (let i = 0; i < base.length; i++) {
            soma += toNum(base[i]) * pesos[i];
        }

        const resto = soma % 11;
        return (resto < 2) ? 0 : 11 - resto;
    };

    const pesos1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    const pesos2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    const base = v.substring(0, 12);
    const dv1 = calcDV(base, pesos1);
    const dv2 = calcDV(base + dv1, pesos2);

    const dvInformado = v.substring(12, 14);

    return dvInformado === `${dv1}${dv2}`;
}

function formatarCNPJAlfanumerico(value) {
    if (!value || value.length !== 14)
        return value;

    return value.replace(
        /^(.{2})(.{3})(.{3})(.{4})(.{2})$/,
        '$1.$2.$3/$4-$5'
    );
}



function isValidWebsite(value) {
    try {
        // Adiciona protocolo se o usuário não colocou
        const withProtocol = value.startsWith("http://") || value.startsWith("https://")
            ? value
            : "http://" + value;

        const url = new URL(withProtocol);

        // Verifica se o hostname tem pelo menos um ponto (ex: www.exemplo.com)
        if (!url.hostname.includes(".")) {
            return false;
        }

        return true;
    } catch (e) {
        return false;
    }
}


/**
 * Formata uma string como CPF, aceitando dígitos e '*' como placeholders.
 * Exemplos:
 *  "12345678909"   -> "123.456.789-09"
 *  "000000002**"   -> "000.000.002-**"
 *  "***"           -> "***"
 *  "12345"         -> "123.45"
 */
function formatCpfWithStars(value) {
    if (!value && value !== '') return value;

    // mantém apenas dígitos e '*' e corta para 11 caracteres
    const chars = value.toString().replace(/[^0-9*]/g, '').slice(0, 11).split('');

    // se vazio, retorna vazio
    if (chars.length === 0) return '';

    const result = [];
    for (let i = 0; i < chars.length; i++) {
        result.push(chars[i]);

        // adiciona separadores somente se houver mais caracteres depois
        if (i === 2 && chars.length > 3) result.push('.');
        if (i === 5 && chars.length > 6) result.push('.');
        if (i === 8 && chars.length > 9) result.push('-');
    }

    return result.join('');
}



$(function () {

    $('.srmid').mask('SRM-0#', {
        translation: {
            '#': {
                pattern: /\d/,
                recursive: true   // ← números ilimitados
            }
        },
        clearIfNotMatch: false,
        onKeyPress: function (value, e, field) {

            let v = value.toUpperCase();

            // Se começar digitando número, adiciona o prefixo
            if (/^\d/.test(v)) {
                v = 'SRM-' + v;
            }

            // Se digitarem SRM sem hífen, corrige
            if (v.startsWith('SRM') && !v.startsWith('SRM-')) {
                v = 'SRM-' + v.replace(/^SRM/, '');
            }

            // Remove qualquer coisa que não seja número após o prefixo
            v = 'SRM-' + v
                .replace(/^SRM-/, '')
                .replace(/\D/g, '');

            field.val(v);
        }
    });

});


$(function () {

    $('.gmdm_id').mask('G#########', {
        translation: {
            '#': {
                pattern: /\d/   // apenas números
            }
        },
        clearIfNotMatch: false,
        onKeyPress: function (value, e, field) {

            let v = value.toUpperCase();

            // Se começar digitando número, adiciona o "G"
            if (/^\d/.test(v)) {
                v = 'G' + v;
            }

            // Garante que só exista um G no início
            v = 'G' + v
                .replace(/^G/, '')   // remove G duplicado
                .replace(/\D/g, '')  // remove não numéricos
                .substring(0, 9);    // limita a 9 números

            field.val(v);
        }
    });

});
``