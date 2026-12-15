<!--
  Day 6 — Automated Testing baseline (EM Rubric D)
  Fresh domain (a cart subtotal display) — same reactivity skill class as the
  points-balance question in Wyrlo's own 2026-09-04 interview (a `computed`
  value that must stay in sync as an underlying reactive list changes), but a
  different, fresh scenario per the "same bug class, fresh code" rule.

  Write Vitest tests for this component: adding/removing a line updates the
  displayed subtotal; changing an existing line's quantity updates it too;
  an empty cart shows 0.00.
-->
<script setup>
import { ref, computed } from 'vue'

const lines = ref([])

const subtotal = computed(() =>
  lines.value.reduce((sum, line) => sum + line.unitPrice * line.quantity, 0)
)

function addLine(line) {
  lines.value.push(line)
}

function removeLine(index) {
  lines.value.splice(index, 1)
}

function updateQuantity(index, quantity) {
  lines.value[index].quantity = quantity
}

defineExpose({ lines, subtotal, addLine, removeLine, updateQuantity })
</script>

<template>
  <div class="cart-subtotal">
    <p>Subtotal: {{ subtotal.toFixed(2) }}</p>
  </div>
</template>
