import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import formulariosService from '@/api/formularios.service'
import type {
  FormularioListResponse,
  FormularioResponse,
  CrearFormularioRequest,
  ActualizarFormularioRequest,
  RevisarFormularioRequest,
  FormularioFilters
} from '@/types'

export const useFormulariosStore = defineStore('formularios', () => {
  const formularios = ref<FormularioListResponse[]>([])
  const formularioActual = ref<FormularioResponse | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  const totalFormularios = computed(() => formularios.value.length)

  const formulariosOrdenados = computed(() => {
    return [...formularios.value].sort((a, b) => {
      return new Date(b.fechaProduccion).getTime() - new Date(a.fechaProduccion).getTime()
    })
  })

  const formulariosPorDestino = computed(() => {
    const grupos: Record<string, FormularioListResponse[]> = {}
    formularios.value.forEach(f => {
      if (!grupos[f.destino]) {
        grupos[f.destino] = []
      }
      grupos[f.destino].push(f)
    })
    return grupos
  })

  async function cargarFormularios(filtros: FormularioFilters = {}): Promise<FormularioListResponse[]> {
    loading.value = true
    error.value = null

    try {
      formularios.value = await formulariosService.obtenerTodos(filtros)
      return formularios.value
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Error al cargar formularios'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function cargarFormularioPorId(id: number): Promise<FormularioResponse> {
    loading.value = true
    error.value = null

    try {
      formularioActual.value = await formulariosService.obtenerPorId(id)
      return formularioActual.value
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Error al cargar formulario'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function crearFormulario(payload: CrearFormularioRequest): Promise<FormularioResponse> {
    loading.value = true
    error.value = null

    try {
      const nuevoFormulario = await formulariosService.crear(payload)

      const formularioParaLista: FormularioListResponse = {
        id: nuevoFormulario.id,
        destino: nuevoFormulario.destino,
        fechaDescongelacion: nuevoFormulario.fechaDescongelacion,
        fechaProduccion: nuevoFormulario.fechaProduccion,
        realizadoPor: nuevoFormulario.realizadoPor,
        revisadoPor: nuevoFormulario.revisadoPor,
        totalRegistros: nuevoFormulario.totalRegistros
      }

      formularios.value.unshift(formularioParaLista)
      return nuevoFormulario
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Error al crear formulario'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function actualizarFormulario(id: number, payload: ActualizarFormularioRequest): Promise<FormularioResponse> {
    loading.value = true
    error.value = null

    try {
      const formularioActualizado = await formulariosService.actualizar(id, payload)

      const index = formularios.value.findIndex(f => f.id === id)
      if (index !== -1) {
        formularios.value[index] = {
          id: formularioActualizado.id,
          destino: formularioActualizado.destino,
          fechaDescongelacion: formularioActualizado.fechaDescongelacion,
          fechaProduccion: formularioActualizado.fechaProduccion,
          realizadoPor: formularioActualizado.realizadoPor,
          revisadoPor: formularioActualizado.revisadoPor,
          totalRegistros: formularioActualizado.totalRegistros
        }
      }

      if (formularioActual.value?.id === id) {
        formularioActual.value = formularioActualizado
      }

      return formularioActualizado
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Error al actualizar formulario'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function revisarFormulario(id: number, payload: RevisarFormularioRequest): Promise<FormularioResponse> {
    loading.value = true
    error.value = null

    try {
      const formularioRevisado = await formulariosService.revisar(id, payload)

      const index = formularios.value.findIndex(f => f.id === id)
      if (index !== -1) {
        formularios.value[index] = {
          ...formularios.value[index],
          revisadoPor: formularioRevisado.revisadoPor
        }
      }

      formularioActual.value = formularioRevisado
      return formularioRevisado
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Error al revisar formulario'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function eliminarFormulario(id: number): Promise<void> {
    loading.value = true
    error.value = null

    try {
      await formulariosService.eliminar(id)
      formularios.value = formularios.value.filter(f => f.id !== id)
      if (formularioActual.value?.id === id) {
        formularioActual.value = null
      }
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Error al eliminar formulario'
      throw err
    } finally {
      loading.value = false
    }
  }

  function limpiarError(): void {
    error.value = null
  }

  function limpiarFormularioActual(): void {
    formularioActual.value = null
  }

  return {
    formularios,
    formularioActual,
    loading,
    error,
    totalFormularios,
    formulariosOrdenados,
    formulariosPorDestino,
    cargarFormularios,
    cargarFormularioPorId,
    crearFormulario,
    actualizarFormulario,
    revisarFormulario,
    eliminarFormulario,
    limpiarError,
    limpiarFormularioActual
  }
})
