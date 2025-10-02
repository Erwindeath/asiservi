<template>
  <div :class="cardClass">
    <div class="flex items-center gap-3">
      <div :class="iconContainerClass">
        <component :is="icon" class="w-6 h-6 text-white" />
      </div>
      <div>
        <p :class="labelClass">{{ label }}</p>
        <p :class="valueClass">{{ value }}</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { Component } from 'vue'

interface Props {
  label: string
  value: string | number
  icon: Component
  variant?: 'blue' | 'green' | 'purple' | 'amber' | 'red'
}

const props = withDefaults(defineProps<Props>(), {
  variant: 'blue'
})

const cardClass = computed(() => {
  const variants = {
    blue: 'card bg-blue-50 border border-blue-200',
    green: 'card bg-green-50 border border-green-200',
    purple: 'card bg-purple-50 border border-purple-200',
    amber: 'card bg-amber-50 border border-amber-200',
    red: 'card bg-red-50 border border-red-200'
  }
  return variants[props.variant]
})

const iconContainerClass = computed(() => {
  const variants = {
    blue: 'w-12 h-12 bg-blue-600 rounded-lg flex items-center justify-center',
    green: 'w-12 h-12 bg-green-600 rounded-lg flex items-center justify-center',
    purple: 'w-12 h-12 bg-purple-600 rounded-lg flex items-center justify-center',
    amber: 'w-12 h-12 bg-amber-600 rounded-lg flex items-center justify-center',
    red: 'w-12 h-12 bg-red-600 rounded-lg flex items-center justify-center'
  }
  return variants[props.variant]
})

const labelClass = computed(() => {
  const variants = {
    blue: 'text-sm text-blue-600 font-medium',
    green: 'text-sm text-green-600 font-medium',
    purple: 'text-sm text-purple-600 font-medium',
    amber: 'text-sm text-amber-600 font-medium',
    red: 'text-sm text-red-600 font-medium'
  }
  return variants[props.variant]
})

const valueClass = computed(() => {
  const variants = {
    blue: 'text-2xl font-bold text-blue-900',
    green: 'text-2xl font-bold text-green-900',
    purple: 'text-2xl font-bold text-purple-900',
    amber: 'text-2xl font-bold text-amber-900',
    red: 'text-2xl font-bold text-red-900'
  }
  return variants[props.variant]
})
</script>
