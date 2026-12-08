<script setup lang="ts">
import { onMounted, ref } from 'vue'

type Status = { app: string; upSeconds: number; [versao: string]: string | number }

const status = ref<Status>()
const nome = ref('Vue')
const mensagem = ref<string>()
const visitas = ref<{ visita: number; total: number }>()
const erro = ref<string>()

async function api<T>(caminho: string, init?: RequestInit): Promise<T> {
  const resposta = await fetch(`/api/${caminho}`, init)
  if (!resposta.ok) throw new Error(`${resposta.status} em /api/${caminho}`)
  return resposta.json()
}

async function tentar(acao: () => Promise<void>) {
  erro.value = undefined
  try {
    await acao()
  } catch (e) {
    erro.value = (e as Error).message
  }
}

onMounted(() => tentar(async () => { status.value = await api('status') }))
const chamar = () => tentar(async () => {
  mensagem.value = (await api<{ mensagem: string }>(`hello?nome=${encodeURIComponent(nome.value)}`)).mensagem
})
const registrarVisita = () => tentar(async () => { visitas.value = await api('visitas', { method: 'POST' }) })
</script>

<template>
  <main>
    <h1>Vue + API na Vercel</h1>
    <p v-if="status">Backend: <code>{{ status }}</code></p>
    <p>
      <input v-model="nome">
      <button @click="chamar">Chamar /api/hello</button>
      <strong v-if="mensagem"> {{ mensagem }}</strong>
    </p>
    <p>
      <button @click="registrarVisita">Registrar visita no banco (Neon)</button>
      <span v-if="visitas"> visita nº {{ visitas.visita }}, total {{ visitas.total }}</span>
    </p>
    <p v-if="erro" class="erro">{{ erro }}</p>
  </main>
</template>

<style>
main { font-family: system-ui, sans-serif; max-width: 40rem; margin: 3rem auto; line-height: 1.6 }
code { font-size: .85em; word-break: break-all }
.erro { color: #b00020 }
</style>
