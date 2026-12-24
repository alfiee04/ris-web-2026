<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { createBooking,getEvents,USE_MOCK } from '../api/bookings'
import { validateBooking } from '../validation'
const router=useRouter()
const first=ref(null)
const emptyForm=()=>({title:'',eventId:'',description:''})
const form=ref(emptyForm()),errors=ref({}),isSubmitting=ref(false),scenario=ref('normal'),apiError=ref('')
const events=ref([])
onMounted(async()=>{first.value?.focus();try{events.value=await getEvents()}catch(e){apiError.value=e.message}})
async function onCreate(){
 if(isSubmitting.value) return
 apiError.value=''
 const result=validateBooking(form.value)
 errors.value=result.errors
 if(Object.keys(result.errors).length) return
 isSubmitting.value=true
 try{
  const created=await createBooking(result.body,scenario.value)
  form.value=emptyForm()
  errors.value={}
  await router.push(USE_MOCK?'/':'/bookings/'+created.id)
 }catch(error){apiError.value=error.message}finally{isSubmitting.value=false}
}
</script>
<template>
 <section><div class="heading"><div><p class="eyebrow">Билетный отдел</p><h1>Новое бронирование</h1><p class="muted">Укажите мероприятие и пожелания посетителя.</p></div></div>
 <form class="panel form-panel" @submit.prevent="onCreate" novalidate>
  <div class="field"><label for="title">Название бронирования</label><input id="title" v-model="form.title" ref="first" placeholder="Например, бронь на джазовый вечер" :aria-invalid="!!errors.title"><p v-if="errors.title" class="error" role="alert">{{errors.title}}</p><p v-else class="hint">От 5 до 80 символов.</p></div>
  <div class="field"><label for="eventId">ID мероприятия</label><select id="eventId" v-model.number="form.eventId" :aria-invalid="!!errors.eventId"><option value="" disabled>Выберите мероприятие</option><option v-for="e in events" :value="e.id" :key="e.id">{{e.name}} (ID {{e.id}})</option></select><p v-if="errors.eventId" class="error" role="alert">{{errors.eventId}}</p></div>
  <div class="field"><label for="description">Описание</label><textarea id="description" v-model="form.description" placeholder="Количество билетов и пожелания к местам" :aria-invalid="!!errors.description"></textarea><p v-if="errors.description" class="error" role="alert">{{errors.description}}</p><p v-else class="hint">От 10 до 500 символов.</p></div>
  <p v-if="apiError" class="alert" role="alert">{{apiError}}</p>
  <div class="actions"><button type="submit" class="primary" :disabled="isSubmitting">{{isSubmitting?'Создаём…':'Создать бронь'}}</button><router-link class="secondary" to="/">Отмена</router-link></div>
  <p class="hint">Номер брони и начальный статус присваиваются автоматически.</p>
 </form>
 <div v-if="USE_MOCK" class="demo"><label for="create-scenario">Учебная проверка ответа API</label><select id="create-scenario" v-model="scenario" :disabled="isSubmitting"><option value="normal">201 — успешное создание</option><option value="400">400 — неверные данные (mock)</option><option value="500">500 — ошибка сервера (mock)</option><option value="offline">Настоящий fetch при выключенном сервере</option></select><p class="hint">Для проверки серверного отказа заполните корректные поля и выберите сценарий.</p></div></section>
</template>
