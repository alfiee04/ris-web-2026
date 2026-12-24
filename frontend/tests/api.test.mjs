import {test} from 'node:test'
import assert from 'node:assert/strict'
import { validateBooking } from '../src/validation.js'
import { mockGet,mockCreate } from '../src/api/mockBookings.js'
import { getBookings,createBooking,ApiError } from '../src/api/bookings.js'
const body={title:'Бронь на концерт',eventId:2,description:'Два места рядом в зале'}
test('валидация и числовой ID',()=>{
 assert.deepEqual(validateBooking(body).errors,{})
 for(const bad of [{...body,title:'abc'},{...body,eventId:'2'},{...body,eventId:1.5},{...body,description:'мало'}]) assert.ok(Object.keys(validateBooking(bad).errors).length>0)
})
test('mock: 200/201/400/500, уникальный номер и статус',async()=>{
 const before=await getBookings()
 assert.equal((await mockGet({scenario:'empty'})).data.length,0)
 const created=await createBooking(body)
 assert.equal(created.status,'New')
 assert.equal(typeof created.id,'number')
 assert.match(created.number,/^BR-/)
 assert.equal(created.eventId,2)
 assert.equal((await getBookings()).length,before.length+1)
 assert.equal((await mockCreate({...body,title:'abc'})).status,400)
 assert.equal((await mockCreate(body,{scenario:'500'})).status,500)
 const created2=await createBooking(body)
 assert.notEqual(created2.id,created.id)
})
test('сообщения об отказах и отсутствии сети',async()=>{
 await assert.rejects(createBooking(body,'400'),e=>e instanceof ApiError&&e.status===400&&e.message==='Проверьте поля')
 await assert.rejects(createBooking(body,'500'),e=>e.status===500&&e.message==='Сервер не смог обработать запрос')
 const fetchOriginal=globalThis.fetch
 try{
  globalThis.fetch=async()=>{throw new TypeError('Failed to fetch')}
  await assert.rejects(getBookings('offline'),e=>e.status===null&&e.message==='Нет связи с сервером')
  globalThis.fetch=async()=>({ok:false,status:400})
  await assert.rejects(createBooking(body,'offline'),e=>e.status===400)
 }finally{globalThis.fetch=fetchOriginal}
})
