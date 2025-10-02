import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useToast } from 'vue-toastification'
import { useFormulariosStore } from '@/stores/formularios.store'
import type { FormularioFilters, FormularioListResponse, SortConfig } from '@/types'

export function useListaFormularios() {
  const router = useRouter()
  const toast = useToast()
  const store = useFormulariosStore()

  const filtros = ref<FormularioFilters>({
    fechaInicio: null,
    fechaFin: null,
    destino: null
  })

  const ordenamiento = ref<SortConfig>({
    field: 'fechaProduccion',
    order: 'desc'
  })

  const busqueda = ref('')
  const cargando = ref(false)
  const mostrarFiltros = ref(false)

  const formulariosOrdenados = computed(() => {
    let resultado = [...store.formularios]

    if (busqueda.value) {
      const termino = busqueda.value.toLowerCase()
      resultado = resultado.filter(f =>
        f.destino.toLowerCase().includes(termino) ||
        f.id.toString().includes(termino)
      )
    }
    resultado.sort((a, b) => {
      const campo = ordenamiento.value.field
      const valorA = a[campo]
      const valorB = b[campo]

      if (valorA == null && valorB == null) return 0
      if (valorA == null) return ordenamiento.value.order === 'asc' ? 1 : -1
      if (valorB == null) return ordenamiento.value.order === 'asc' ? -1 : 1

      if (valorA < valorB) return ordenamiento.value.order === 'asc' ? -1 : 1
      if (valorA > valorB) return ordenamiento.value.order === 'asc' ? 1 : -1
      return 0
    })

    return resultado
  })

  const totalFormularios = computed(() => store.formularios.length)
  const totalFiltrados = computed(() => formulariosOrdenados.value.length)

  async function cargarFormularios() {
    cargando.value = true
    try {
      await store.cargarFormularios(filtros.value)
    } catch (error) {
      toast.error('Error al cargar formularios')
    } finally {
      cargando.value = false
    }
  }

  async function eliminarFormulario(id: number) {
    if (!confirm('¿Estás seguro de eliminar este formulario?')) {
      return
    }

    try {
      await store.eliminarFormulario(id)
      toast.success('Formulario eliminado correctamente')
    } catch (error) {
      toast.error('Error al eliminar formulario')
    }
  }

  function verDetalle(id: number) {
    router.push(`/formularios/${id}`)
  }

  function editarFormulario(id: number) {
    router.push(`/formularios/${id}/editar`)
  }

  function cambiarOrden(campo: keyof FormularioListResponse) {
    if (ordenamiento.value.field === campo) {
      ordenamiento.value.order = ordenamiento.value.order === 'asc' ? 'desc' : 'asc'
    } else {
      ordenamiento.value.field = campo
      ordenamiento.value.order = 'asc'
    }
  }

  function limpiarFiltros() {
    filtros.value = {
      fechaInicio: null,
      fechaFin: null,
      destino: null
    }
    busqueda.value = ''
    cargarFormularios()
  }

  return {
    filtros,
    ordenamiento,
    busqueda,
    cargando,
    mostrarFiltros,
    formulariosOrdenados,
    totalFormularios,
    totalFiltrados,
    cargarFormularios,
    eliminarFormulario,
    verDetalle,
    editarFormulario,
    cambiarOrden,
    limpiarFiltros
  }
}
