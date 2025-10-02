<template>
  <div class="space-y-6">
    <!-- Header -->
    <PageHeader title="Detalle del Formulario">
      <template #actions>
        <button @click="volver" class="btn btn-secondary">
          <ArrowLeftIcon class="w-5 h-5" />
          Volver
        </button>
        <router-link
          v-if="formulario"
          :to="`/formularios/${formulario.id}/editar`"
          class="btn btn-primary"
        >
          <PencilIcon class="w-5 h-5" />
          Editar
        </router-link>
        <button
          v-if="formulario"
          @click="abrirRevision"
          class="btn btn-success"
        >
          <CheckCircleIcon class="w-5 h-5" />
          {{ formulario.revisadoPor ? 'Actualizar revision' : 'Marcar como revisado' }}
        </button>
      </template>
    </PageHeader>

    <!-- Loading -->
    <LoadingSpinner v-if="store.loading" size="lg" message="Cargando formulario..." />

    <!-- Contenido -->
    <div v-else-if="formulario" class="space-y-6">
      <!-- Informacion general -->
      <div class="card">
        <h2 class="card-header">Informacion General</h2>
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div>
            <label class="label">Destino</label>
            <p class="text-lg font-semibold text-gray-900">{{ formulario.destino }}</p>
          </div>
          <div>
            <label class="label">Fecha de Produccion</label>
            <p class="text-lg font-semibold text-gray-900">
              {{ formatDate(formulario.fechaProduccion, 'dd/MM/yyyy') }}
            </p>
          </div>
          <div>
            <label class="label">Fecha de Descongelacion</label>
            <p class="text-gray-700">
              {{ formatDate(formulario.fechaDescongelacion, 'dd/MM/yyyy') }}
            </p>
          </div>
          <div>
            <label class="label">Total de Registros</label>
            <p class="text-gray-700">{{ formulario.totalRegistros }} registro(s)</p>
          </div>
          <div v-if="formulario.realizadoPor">
            <label class="label">Realizado por</label>
            <p class="text-gray-700">{{ formulario.realizadoPor }}</p>
          </div>
          <div>
            <label class="label">Revisado por</label>
            <p class="text-gray-700">
              {{ formulario.revisadoPor || 'Pendiente de revision' }}
            </p>
          </div>
        </div>
      </div>

      <!-- Tabla de registros -->
      <div class="card">
        <h2 class="card-header">Registros de Temperatura</h2>

        <TablaRegistros v-if="tieneRegistros" :registros="formulario.registros" />

        <EmptyState
          v-else
          title="No hay registros"
          description="No hay registros de temperatura para este formulario"
        />
      </div>

      <!-- Estadisticas -->
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <EstadisticaCard
          label="Temp. Promedio"
          :value="temperaturaPromedio"
          :icon="ThermometerSnowflakeIcon"
          variant="blue"
        />
        <EstadisticaCard
          label="Temp. Minima"
          :value="temperaturaMinima"
          :icon="TrendingDownIcon"
          variant="green"
        />
        <EstadisticaCard
          label="Temp. Maxima"
          :value="temperaturaMaxima"
          :icon="TrendingUpIcon"
          variant="red"
        />
      </div>
    </div>

    <!-- Error -->
    <EmptyState
      v-else
      :icon="AlertCircleIcon"
      title="Formulario no encontrado"
      description="El formulario que buscas no existe o fue eliminado."
    >
      <template #action>
        <button @click="volver" class="btn btn-primary">
          Volver a la lista
        </button>
      </template>
    </EmptyState>
  </div>

  <Teleport to="body">
    <div
      v-if="mostrarModalRevision"
      class="modal-overlay"
      @click.self="cerrarRevision"
    >
      <div class="modal-content max-w-lg">
        <div class="modal-header">
          <h3 class="text-lg font-semibold text-gray-900">
            {{ formulario?.revisadoPor ? 'Actualizar revision' : 'Marcar como revisado' }}
          </h3>
          <button class="btn btn-sm btn-secondary" @click="cerrarRevision">
            Cerrar
          </button>
        </div>
        <div class="modal-body space-y-4">
          <p class="text-sm text-gray-600">
            Ingresa tu nombre para dejar constancia de quien reviso el formulario.
          </p>
          <div class="form-group mb-0">
            <label class="label label-required">Nombre del revisor</label>
            <input
              v-model="nombreRevisor"
              type="text"
              class="input"
              :class="{ 'input-error': !!revisionError }"
              placeholder="Ej: Ana Martinez"
              autofocus
            />
            <p v-if="revisionError" class="error-message">
              {{ revisionError }}
            </p>
          </div>
        </div>
        <div class="modal-footer">
          <button class="btn btn-secondary" @click="cerrarRevision" :disabled="guardandoRevision">
            Cancelar
          </button>
          <button class="btn btn-success" @click="guardarRevision" :disabled="guardandoRevision">
            {{ guardandoRevision ? 'Guardando...' : 'Guardar revision' }}
          </button>
        </div>
      </div>
    </div>
  </Teleport>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useToast } from 'vue-toastification'
import { useFormulariosStore } from '@/stores/formularios.store'
import { useFormularioDetalle } from '@/composables/useFormularioDetalle'
import { formatDate } from '@/utils/formatters'
import {
  ArrowLeftIcon,
  PencilIcon,
  AlertCircleIcon,
  ThermometerSnowflakeIcon,
  TrendingDownIcon,
  TrendingUpIcon,
  CheckCircleIcon
} from 'lucide-vue-next'

import PageHeader from '@/components/PageHeader.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import EmptyState from '@/components/EmptyState.vue'
import TablaRegistros from '@/components/TablaRegistros.vue'
import EstadisticaCard from '@/components/EstadisticaCard.vue'

const router = useRouter()
const route = useRoute()
const toast = useToast()
const store = useFormulariosStore()

const formulario = computed(() => store.formularioActual)

const {
  temperaturaPromedio,
  temperaturaMinima,
  temperaturaMaxima,
  tieneRegistros
} = useFormularioDetalle(formulario)

const mostrarModalRevision = ref(false)
const nombreRevisor = ref('')
const revisionError = ref('')
const guardandoRevision = ref(false)

async function cargarDatos() {
  const id = Number(route.params.id)
  if (!id) {
    toast.error('ID de formulario invalido')
    volver()
    return
  }

  try {
    store.limpiarFormularioActual()
    await store.cargarFormularioPorId(id)
  } catch (error) {
    toast.error('Error al cargar el formulario')
  }
}

onMounted(() => {
  cargarDatos()
})

watch(() => route.params.id, newId => {
  if (newId) {
    cargarDatos()
  }
})

function volver() {
  router.push('/formularios')
}

function abrirRevision() {
  nombreRevisor.value = formulario.value?.revisadoPor ?? ''
  revisionError.value = ''
  mostrarModalRevision.value = true
}

function cerrarRevision() {
  if (guardandoRevision.value) return
  mostrarModalRevision.value = false
}

async function guardarRevision() {
  if (!nombreRevisor.value.trim()) {
    revisionError.value = 'El nombre del revisor es obligatorio'
    return
  }

  if (!formulario.value) {
    toast.error('No hay formulario seleccionado')
    return
  }

  guardandoRevision.value = true
  revisionError.value = ''

  try {
    await store.revisarFormulario(formulario.value.id, {
      revisadoPor: nombreRevisor.value.trim()
    })
    toast.success('Revision registrada correctamente')
    mostrarModalRevision.value = false
  } catch (error) {
    console.error('Error al guardar revision:', error)
    toast.error('No se pudo registrar la revision')
  } finally {
    guardandoRevision.value = false
  }
}
</script>

