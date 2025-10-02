<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
      <div>
        <h1 class="page-title">Formularios de Control</h1>
        <p class="page-subtitle">Gestión de registros de temperatura</p>
      </div>
      <router-link to="/formularios/nuevo" class="btn btn-primary">
        <PlusIcon class="w-5 h-5" />
        Nuevo Formulario
      </router-link>
    </div>

    <!-- Filtros -->
    <div class="card">
      <div class="flex items-center justify-between mb-4">
        <h3 class="text-lg font-semibold text-gray-800">Filtros</h3>
        <button
          v-if="hayFiltrosActivos"
          @click="limpiarFiltros"
          class="text-sm text-primary-600 hover:text-primary-700 flex items-center gap-1"
        >
          <XIcon class="w-4 h-4" />
          Limpiar filtros
        </button>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div class="form-group mb-0">
          <label class="label">Fecha Inicio</label>
          <input
            v-model="filtros.fechaInicio"
            type="date"
            class="input"
            @change="aplicarFiltros"
          />
        </div>

        <div class="form-group mb-0">
          <label class="label">Fecha Fin</label>
          <input
            v-model="filtros.fechaFin"
            type="date"
            class="input"
            @change="aplicarFiltros"
          />
        </div>

        <div class="form-group mb-0">
          <label class="label">Destino</label>
          <input
            v-model="filtros.destino"
            type="text"
            class="input"
            placeholder="Buscar por destino..."
            @input="aplicarFiltros"
          />
        </div>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="store.loading" class="flex justify-center py-12">
      <div class="spinner"></div>
    </div>

    <!-- Lista de formularios -->
    <div v-else-if="store.formularios.length > 0" class="space-y-4">
      <div
        v-for="formulario in store.formulariosOrdenados"
        :key="formulario.id"
        class="card hover:shadow-lg transition-shadow cursor-pointer"
        @click="verDetalle(formulario.id)"
      >
        <div class="flex flex-col sm:flex-row justify-between gap-4">
          <div class="flex-1">
            <div class="flex items-start gap-3">
              <div class="w-12 h-12 bg-primary-100 rounded-lg flex items-center justify-center flex-shrink-0">
                <ClipboardListIcon class="w-6 h-6 text-primary-600" />
              </div>
              <div class="flex-1 min-w-0">
                <h3 class="text-lg font-semibold text-gray-900 mb-1">
                  {{ formulario.destino }}
                </h3>
                <div class="flex flex-wrap gap-x-4 gap-y-1 text-sm text-gray-600">
                  <span class="flex items-center gap-1">
                    <CalendarIcon class="w-4 h-4" />
                    {{ formatDate(formulario.fechaProduccion) }}
                  </span>
                  <span class="flex items-center gap-1">
                    <PackageIcon class="w-4 h-4" />
                    {{ formulario.totalRegistros }} registro(s)
                  </span>
                </div>
              </div>
            </div>
          </div>

          <div class="flex items-center gap-2 sm:flex-col sm:items-end">
            <button
              @click.stop="editarFormulario(formulario.id)"
              class="btn btn-sm btn-outline"
              title="Editar"
            >
              <PencilIcon class="w-4 h-4" />
              <span class="hidden sm:inline">Editar</span>
            </button>
            <button
              @click.stop="confirmarEliminar(formulario.id)"
              class="btn btn-sm btn-danger"
              title="Eliminar"
            >
              <TrashIcon class="w-4 h-4" />
              <span class="hidden sm:inline">Eliminar</span>
            </button>
          </div>
        </div>

        <!-- Info adicional -->
        <div v-if="formulario.realizadoPor || formulario.revisadoPor" class="mt-4 pt-4 border-t">
          <div class="grid grid-cols-1 sm:grid-cols-2 gap-2 text-sm text-gray-600">
            <span v-if="formulario.realizadoPor">
              <strong>Realizado por:</strong> {{ formulario.realizadoPor }}
            </span>
            <span v-if="formulario.revisadoPor">
              <strong>Revisado por:</strong> {{ formulario.revisadoPor }}
            </span>
          </div>
        </div>
      </div>
    </div>

    <!-- Empty state -->
    <div v-else class="card text-center py-12">
      <FileXIcon class="w-16 h-16 mx-auto text-gray-400 mb-4" />
      <h3 class="text-lg font-medium text-gray-900 mb-2">No hay formularios</h3>
      <p class="text-gray-600 mb-6">
        {{ hayFiltrosActivos ? 'No se encontraron formularios con los filtros aplicados' : 'Comienza creando tu primer formulario' }}
      </p>
      <router-link v-if="!hayFiltrosActivos" to="/formularios/nuevo" class="btn btn-primary">
        <PlusIcon class="w-5 h-5" />
        Crear Primer Formulario
      </router-link>
    </div>
  </div>

  <!-- Modal de confirmación -->
  <Teleport to="body">
    <div
      v-if="mostrarModalEliminar"
      class="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4"
      @click.self="cancelarEliminar"
    >
      <div class="bg-white rounded-lg shadow-xl max-w-md w-full p-6 fade-in">
        <div class="flex items-center gap-3 mb-4">
          <div class="w-12 h-12 bg-red-100 rounded-full flex items-center justify-center">
            <AlertTriangleIcon class="w-6 h-6 text-red-600" />
          </div>
          <h3 class="text-lg font-semibold text-gray-900">Confirmar eliminación</h3>
        </div>
        <p class="text-gray-600 mb-6">
          ¿Estás seguro de que deseas eliminar este formulario? Esta acción no se puede deshacer.
        </p>
        <div class="flex justify-end gap-3">
          <button @click="cancelarEliminar" class="btn btn-secondary">
            Cancelar
          </button>
          <button @click="eliminarFormulario" class="btn btn-danger" :disabled="eliminando">
            <TrashIcon class="w-5 h-5" />
            {{ eliminando ? 'Eliminando...' : 'Eliminar' }}
          </button>
        </div>
      </div>
    </div>
  </Teleport>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeMount, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useToast } from 'vue-toastification'
import { useFormulariosStore } from '@/stores/formularios.store'
import { formatDate } from '@/utils/formatters'
import {
  PlusIcon,
  ClipboardListIcon,
  CalendarIcon,
  PackageIcon,
  PencilIcon,
  TrashIcon,
  FileXIcon,
  XIcon,
  AlertTriangleIcon
} from 'lucide-vue-next'
import type { FormularioFilters } from '@/types'

const router = useRouter()
const toast = useToast()
const store = useFormulariosStore()

const filtros = ref<FormularioFilters>({
  fechaInicio: null,
  fechaFin: null,
  destino: null
})

const mostrarModalEliminar = ref(false)
const formularioAEliminar = ref<number | null>(null)
const eliminando = ref(false)

const hayFiltrosActivos = computed(() => {
  return !!(filtros.value.fechaInicio || filtros.value.fechaFin || filtros.value.destino)
})

// Cargar datos antes de montar
onBeforeMount(() => {
  cargarFormularios()
})

// También cargar cuando se monta (por si acaso)
onMounted(() => {
  cargarFormularios()
})

async function cargarFormularios() {
  try {
    await store.cargarFormularios(filtros.value)
  } catch (error) {
    toast.error('Error al cargar los formularios')
  }
}

function aplicarFiltros() {
  cargarFormularios()
}

function limpiarFiltros() {
  filtros.value = {
    fechaInicio: null,
    fechaFin: null,
    destino: null
  }
  cargarFormularios()
}

function verDetalle(id: number) {
  router.push(`/formularios/${id}`)
}

function editarFormulario(id: number) {
  router.push(`/formularios/${id}/editar`)
}

function confirmarEliminar(id: number) {
  formularioAEliminar.value = id
  mostrarModalEliminar.value = true
}

function cancelarEliminar() {
  mostrarModalEliminar.value = false
  formularioAEliminar.value = null
}

async function eliminarFormulario() {
  if (!formularioAEliminar.value) return

  eliminando.value = true
  try {
    await store.eliminarFormulario(formularioAEliminar.value)
    toast.success('Formulario eliminado correctamente')
    mostrarModalEliminar.value = false
    formularioAEliminar.value = null
  } catch (error) {
    toast.error('Error al eliminar el formulario')
  } finally {
    eliminando.value = false
  }
}
</script>