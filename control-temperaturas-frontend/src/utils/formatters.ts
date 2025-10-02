import { format, parseISO } from 'date-fns'
import { es } from 'date-fns/locale'

/**
 * Formatea una fecha a formato legible
 */
export function formatDate(date: string | Date | null | undefined, formatStr: string = 'dd/MM/yyyy'): string {
  if (!date) return '-'
  try {
    const dateObj = typeof date === 'string' ? parseISO(date) : date
    return format(dateObj, formatStr, { locale: es })
  } catch (error) {
    console.error('Error al formatear fecha:', error)
    return '-'
  }
}

/**
 * Formatea una fecha para mostrar con día de la semana
 */
export function formatDateLong(date: string | Date | null | undefined): string {
  return formatDate(date, "EEEE, dd 'de' MMMM 'de' yyyy")
}

/**
 * Formatea una hora (TimeSpan de .NET)
 */
export function formatTime(time: string | null | undefined): string {
  if (!time) return '-'
  try {
    const parts = time.split(':')
    return `${parts[0]}:${parts[1]}`
  } catch (error) {
    console.error('Error al formatear hora:', error)
    return '-'
  }
}

/**
 * Formatea una temperatura
 */
export function formatTemperature(temp: number | null | undefined): string {
  if (temp === null || temp === undefined) return '-'
  return `${temp.toFixed(1)}°C`
}

/**
 * Convierte una hora "HH:mm" a formato TimeSpan "HH:mm:ss"
 */
export function toTimeSpan(time: string | null | undefined): string | null {
  if (!time) return null
  return `${time}:00`
}

/**
 * Convierte un TimeSpan "HH:mm:ss" a formato "HH:mm"
 */
export function fromTimeSpan(timeSpan: string | null | undefined): string {
  if (!timeSpan) return ''
  return formatTime(timeSpan)
}

/**
 * Convierte una fecha a formato ISO para el backend
 */
export function toISODate(date: string | Date | null | undefined): string | null {
  if (!date) return null
  try {
    const dateObj = typeof date === 'string' ? new Date(date) : date
    return dateObj.toISOString().split('T')[0]
  } catch (error) {
    console.error('Error al convertir fecha a ISO:', error)
    return null
  }
}

/**
 * Valida si una temperatura está en rango válido
 */
export function isValidTemperature(temp: number | null | undefined): boolean {
  return temp !== null && temp !== undefined && temp >= -40 && temp <= 10
}

/**
 * Obtiene el color según la temperatura
 */
export function getTemperatureColor(temp: number | null | undefined): string {
  if (temp === null || temp === undefined) return 'text-gray-500'
  if (temp < -20) return 'text-blue-600'
  if (temp >= -20 && temp < -15) return 'text-green-600'
  if (temp >= -15 && temp < -10) return 'text-yellow-600'
  return 'text-red-600'
}

/**
 * Obtiene la clase de badge según la temperatura
 */
export function getTemperatureBadge(temp: number | null | undefined): string {
  if (temp === null || temp === undefined) return 'badge-info'
  if (temp < -20) return 'badge-info'
  if (temp >= -20 && temp < -15) return 'badge-success'
  if (temp >= -15 && temp < -10) return 'badge-warning'
  return 'badge-danger'
}

/**
 * Trunca un texto a una longitud máxima
 */
export function truncate(text: string | null | undefined, maxLength: number = 50): string {
  if (!text) return ''
  if (text.length <= maxLength) return text
  return text.substring(0, maxLength) + '...'
}

/**
 * Formatea un número con separadores de miles
 */
export function formatNumber(num: number | null | undefined): string {
  if (num === null || num === undefined) return '0'
  return new Intl.NumberFormat('es-ES').format(num)
}