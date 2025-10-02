import { computed, type ComputedRef, type Ref } from 'vue'
import type { FormularioResponse } from '@/types'
import { formatTemperature } from '@/utils/formatters'

export function useFormularioDetalle(formulario: ComputedRef<FormularioResponse | null> | Ref<FormularioResponse | null>) {
  const temperaturaPromedio = computed(() => {
    if (!formulario.value?.registros.length) return '-'
    const sum = formulario.value.registros.reduce((acc, r) => acc + r.temperaturaProducto, 0)
    const avg = sum / formulario.value.registros.length
    return formatTemperature(avg)
  })

  const temperaturaMinima = computed(() => {
    if (!formulario.value?.registros.length) return '-'
    const min = Math.min(...formulario.value.registros.map(r => r.temperaturaProducto))
    return formatTemperature(min)
  })

  const temperaturaMaxima = computed(() => {
    if (!formulario.value?.registros.length) return '-'
    const max = Math.max(...formulario.value.registros.map(r => r.temperaturaProducto))
    return formatTemperature(max)
  })

  const tieneRegistros = computed(() => {
    return (formulario.value?.registros.length ?? 0) > 0
  })

  return {
    temperaturaPromedio,
    temperaturaMinima,
    temperaturaMaxima,
    tieneRegistros
  }
}
