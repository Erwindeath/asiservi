<template>
  <div class="flex justify-center" :class="containerClass">
    <div :class="spinnerClass"></div>
    <p v-if="message" class="mt-4 text-gray-600">{{ message }}</p>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

interface Props {
  size?: 'sm' | 'md' | 'lg'
  message?: string
  fullHeight?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  size: 'md',
  fullHeight: false
})

const containerClass = computed(() => {
  return props.fullHeight ? 'py-12' : 'py-6'
})

const spinnerClass = computed(() => {
  const sizes = {
    sm: 'spinner spinner-sm',
    md: 'spinner',
    lg: 'spinner spinner-lg'
  }
  return sizes[props.size]
})
</script>
