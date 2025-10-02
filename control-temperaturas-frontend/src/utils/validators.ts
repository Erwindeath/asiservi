/**
 * Validaciones para formularios
 */

export const validators = {
  required: (value: any): boolean => {
    if (value === null || value === undefined) return false
    if (typeof value === 'string') return value.trim().length > 0
    if (typeof value === 'number') return true
    if (Array.isArray(value)) return value.length > 0
    return !!value
  },

  minLength: (min: number) => (value: string): boolean => {
    return value ? value.length >= min : false
  },

  maxLength: (max: number) => (value: string): boolean => {
    return value ? value.length <= max : true
  },

  email: (value: string): boolean => {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
    return emailRegex.test(value)
  },

  numeric: (value: any): boolean => {
    return !isNaN(Number(value))
  },

  temperature: (value: number): boolean => {
    return value >= -40 && value <= 10
  },

  time: (value: string): boolean => {
    const timeRegex = /^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$/
    return timeRegex.test(value)
  },

  date: (value: string): boolean => {
    const date = new Date(value)
    return !isNaN(date.getTime())
  },

  positiveNumber: (value: number): boolean => {
    return value > 0
  },

  integer: (value: any): boolean => {
    return Number.isInteger(Number(value))
  }
}

/**
 * Mensajes de error para validaciones
 */
export const errorMessages = {
  required: 'Este campo es requerido',
  minLength: (min: number) => `Debe tener al menos ${min} caracteres`,
  maxLength: (max: number) => `Debe tener máximo ${max} caracteres`,
  email: 'Debe ser un correo electrónico válido',
  numeric: 'Debe ser un número válido',
  temperature: 'La temperatura debe estar entre -40°C y 10°C',
  time: 'Debe ser una hora válida (HH:mm)',
  date: 'Debe ser una fecha válida',
  positiveNumber: 'Debe ser un número positivo',
  integer: 'Debe ser un número entero'
}