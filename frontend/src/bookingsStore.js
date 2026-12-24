import { ref } from 'vue'
// Единое клиентское состояние списка. На ЛР6 его наполняет API.
export const items=ref([])
export function replaceItems(data){items.value=data}
