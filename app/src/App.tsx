import { type FormEvent, useEffect, useState } from 'react'
import './App.css'

type Product = { id: number; name: string; price: number; quantity: number }
type FormState = { name: string; price: string; quantity: string }

const emptyForm: FormState = { name: '', price: '', quantity: '' }

export default function App() {
  const [items, setItems] = useState<Product[]>([])
  const [form, setForm] = useState<FormState>(emptyForm)
  const [editId, setEditId] = useState<number | null>(null)
  const [error, setError] = useState('')

  const load = async () => {
    try {
      const res = await fetch('/api/products')
      if (!res.ok) throw new Error()
      setItems(await res.json())
      setError('')
    } catch {
      setError('Không tải được dữ liệu từ API')
    }
  }

  useEffect(() => {
    void load()
  }, [])

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    const body = JSON.stringify({
      name: form.name,
      price: Number(form.price),
      quantity: Number(form.quantity),
    })
    const res = await fetch(editId ? `/api/products/${editId}` : '/api/products', {
      method: editId ? 'PUT' : 'POST',
      headers: { 'Content-Type': 'application/json' },
      body,
    })
    if (!res.ok) {
      setError('Lưu thất bại, kiểm tra lại dữ liệu')
      return
    }
    setForm(emptyForm)
    setEditId(null)
    await load()
  }

  const edit = (p: Product) => {
    setEditId(p.id)
    setForm({ name: p.name, price: String(p.price), quantity: String(p.quantity) })
  }

  const remove = async (id: number) => {
    if (!confirm('Xóa sản phẩm này?')) return
    await fetch(`/api/products/${id}`, { method: 'DELETE' })
    await load()
  }

  return (
    <div className="crud">
      <h1>Quản lý sản phẩm</h1>
      {error && <p className="error">{error}</p>}

      <form onSubmit={submit}>
        <input placeholder="Tên" value={form.name} required
          onChange={(e) => setForm({ ...form, name: e.target.value })} />
        <input placeholder="Giá" type="number" min="0" step="0.01" value={form.price} required
          onChange={(e) => setForm({ ...form, price: e.target.value })} />
        <input placeholder="Số lượng" type="number" min="0" value={form.quantity} required
          onChange={(e) => setForm({ ...form, quantity: e.target.value })} />
        <button type="submit">{editId ? 'Cập nhật' : 'Thêm'}</button>
        {editId && (
          <button type="button" onClick={() => { setEditId(null); setForm(emptyForm) }}>Hủy</button>
        )}
      </form>

      <table>
        <thead>
          <tr><th>ID</th><th>Tên</th><th>Giá</th><th>Số lượng</th><th></th></tr>
        </thead>
        <tbody>
          {items.map((p) => (
            <tr key={p.id}>
              <td>{p.id}</td>
              <td>{p.name}</td>
              <td>{p.price}</td>
              <td>{p.quantity}</td>
              <td>
                <button onClick={() => edit(p)}>Sửa</button>{' '}
                <button onClick={() => remove(p.id)}>Xóa</button>
              </td>
            </tr>
          ))}
          {items.length === 0 && <tr><td colSpan={5}>Chưa có dữ liệu</td></tr>}
        </tbody>
      </table>
    </div>
  )
}