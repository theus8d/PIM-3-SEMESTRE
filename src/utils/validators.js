/**
 * Validadores para formulários e dados
 * Centraliza todas as regras de validação
 */

import { CONFIG } from '../config/constants.js';

/**
 * Valida email
 */
function validateEmail(email) {
  return CONFIG.VALIDATION.EMAIL_REGEX.test(email);
}

/**
 * Valida senha (mínimo 8 caracteres, 1 número e 1 especial)
 */
function validatePassword(senha) {
  return CONFIG.VALIDATION.PASSWORD_REGEX.test(senha);
}

/**
 * Valida confirmação de senha
 */
function validatePasswordMatch(senha, confirma) {
  return senha === confirma && senha.length > 0;
}

/**
 * Valida CPF
 */
function validateCPF(cpf) {
  cpf = cpf.replace(/\D/g, '');
  
  if (cpf.length !== 11 || /^(\d)\1{10}$/.test(cpf)) {
    return false;
  }

  // Validar primeiro dígito
  let sum = 0;
  let rest;
  for (let i = 1; i <= 9; i++) {
    sum += parseInt(cpf.substring(i - 1, i)) * (11 - i);
  }
  rest = (sum * 10) % 11;
  if (rest === 10 || rest === 11) rest = 0;
  if (rest !== parseInt(cpf.substring(9, 10))) return false;

  // Validar segundo dígito
  sum = 0;
  for (let i = 1; i <= 10; i++) {
    sum += parseInt(cpf.substring(i - 1, i)) * (12 - i);
  }
  rest = (sum * 10) % 11;
  if (rest === 10 || rest === 11) rest = 0;
  if (rest !== parseInt(cpf.substring(10, 11))) return false;

  return true;
}

/**
 * Valida CEP
 */
function validateCEP(cep) {
  const cleanCep = cep.replace(/\D/g, '');
  return CONFIG.VALIDATION.CEP_REGEX.test(cleanCep);
}

/**
 * Valida telefone
 */
function validatePhone(phone) {
  const cleanPhone = phone.replace(/\D/g, '');
  return CONFIG.VALIDATION.PHONE_REGEX.test(cleanPhone);
}

/**
 * Valida URL
 */
function validateURL(url) {
  try {
    new URL(url);
    return true;
  } catch {
    return false;
  }
}

/**
 * Valida data (YYYY-MM-DD)
 */
function validateDate(date) {
  const dateObj = new Date(date);
  return dateObj instanceof Date && !isNaN(dateObj);
}

/**
 * Valida data futura
 */
function validateFutureDate(date) {
  const dateObj = new Date(date);
  return validateDate(date) && dateObj > new Date();
}

/**
 * Limpa strings (trim, remove caracteres especiais)
 */
function cleanString(str) {
  return str.trim().replace(/\s+/g, ' ');
}

/**
 * Formata CPF
 */
function formatCPF(cpf) {
  return cpf
    .replace(/\D/g, '')
    .replace(/(\d{3})(\d)/, '$1.$2')
    .replace(/(\d{3})(\d)/, '$1.$2')
    .replace(/(\d{3})(\d{2})$/, '$1-$2');
}

/**
 * Formata CEP
 */
function formatCEP(cep) {
  return cep.replace(/\D/g, '').replace(/(\d{5})(\d)/, '$1-$2');
}

/**
 * Formata telefone
 */
function formatPhone(phone) {
  const cleaned = phone.replace(/\D/g, '');
  if (cleaned.length === 10) {
    return cleaned.replace(/(\d{2})(\d{4})(\d{4})/, '($1) $2-$3');
  } else if (cleaned.length === 11) {
    return cleaned.replace(/(\d{2})(\d{5})(\d{4})/, '($1) $2-$3');
  }
  return phone;
}

export {
  validateEmail,
  validatePassword,
  validatePasswordMatch,
  validateCPF,
  validateCEP,
  validatePhone,
  validateURL,
  validateDate,
  validateFutureDate,
  cleanString,
  formatCPF,
  formatCEP,
  formatPhone
};
