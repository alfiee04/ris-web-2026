<script setup>
import { onMounted,ref } from 'vue'
import { items,replaceItems } from '../bookingsStore'
import { getBookings,getEvents,USE_MOCK } from '../api/bookings'
import { user } from '../session'
import BookingTable from '../components/BookingTable.vue'
const screen=ref('loading'),message=ref(''),scenario=ref('normal'),events=ref([])
async function load(){
 screen.value='loading';message.value=''
 try{
  const data=await getBookings(scenario.value)
  events.value=await getEvents()
  replaceItems(data)
  screen.value=data.length?'data':'empty'
 }catch(error){
  message.value=error.message
  screen.value='error'
 }
}
onMounted(load)
</script>
<template>
 <section>
 <div class="heading"><div><p class="eyebrow">Рабочий журнал</p><h1>Бронирования</h1><p class="muted">{{user?.role==='Cashier'?'Ваши назначенные бронирования.':'Запросы на оформление билетов и их текущие статусы.'}}</p></div><router-link v-if="user?.role==='Administrator' || USE_MOCK" class="primary" to="/new">+ Создать бронь</router-link></div>
 <div v-if="screen==='loading'" class="panel state" role="status">Загрузка…</div>
 <div v-else-if="screen==='empty'" class="panel state">Записей пока нет. <router-link v-if="user?.role==='Administrator' || USE_MOCK" to="/new">Создать бронь</router-link></div>
 <div v-else-if="screen==='error'" class="panel panel-pad"><p class="alert" role="alert">{{message}}</p><button class="secondary" @click="load">Повторить запрос</button></div>
 <template v-else><BookingTable :items="items" :events="events"/><p class="meta">Всего записей: {{items.length}}</p></template>
 <div class="demo" v-if="USE_MOCK">
  <label for="scenario">Учебная проверка API · источник: mock</label>
  <select id="scenario" v-model="scenario" :disabled="screen==='loading'"><option value="normal">Обычный список</option><option value="empty">Пустой ответ 200 []</option><option value="500">Ошибка 500</option><option value="offline">Настоящий fetch при выключенном сервере</option></select>
  <button class="secondary" @click="load" :disabled="screen==='loading'">Проверить сценарий</button>
 </div></section>
</template>
