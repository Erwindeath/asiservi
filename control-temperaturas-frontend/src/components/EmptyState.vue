<template>
  <div class="text-center py-12">
    <component
      v-if="icon"
      :is="icon"
      :class="iconClass"
      class="mx-auto mb-4"
    />
    <h3 v-if="title" class="text-lg font-medium text-gray-900 mb-2">{{ title }}</h3>
    <p v-if="description" class="text-gray-600 mb-6">{{ description }}</p>
    <slot name="action"></slot>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { Component } from 'vue'

interface Props {
  icon?: Component
  title?: string
  description?: string
  iconSize?: 'sm' | 'md' | 'lg'
}

const props = withDefaults(defineProps<Props>(), {
  iconSize: 'lg'
})

const iconClass = computed(() => {
  const sizes = {
    sm: 'w-12 h-12 text-gray-400',
    md: 'w-16 h-16 text-gray-400',
    lg: 'w-20 h-20 text-gray-400'
  }
  return sizes[props.iconSize]
})
</script>
