import { useEffect, useMemo, useState } from "react";
import "./App.css";

const API_BASE_URL = "https://localhost:7272/api";

type Medication = {
  id: string;
  name: string;
  atcCode: string;
  form: string;
  strength: string;
  currentStock: number;
  minimumStock: number;
  isBelowMinimumStock: boolean;
};

type CareUnit = {
  id: string;
  name: string;
  location?: string;
};

type OrderStatus = "Draft" | "Sent" | "Confirmed" | "Delivered";

type OrderItem = {
  medicationId: string;
  medicationName: string;
  atcCode: string;
  form: string;
  strength: string;
  quantity: number;
};

type Order = {
  id: string;
  careUnitId: string;
  careUnitName: string;
  status: OrderStatus;
  notes?: string;
  createdAtUtc: string;
  deliveredAtUtc?: string;
  items: OrderItem[];
};

type MedicationForm = {
  name: string;
  atcCode: string;
  form: string;
  strength: string;
  currentStock: number;
  minimumStock: number;
};

type OrderFormItem = {
  medicationId: string;
  quantity: number;
};

function App() {
  const [medications, setMedications] = useState<Medication[]>([]);
  const [careUnits, setCareUnits] = useState<CareUnit[]>([]);
  const [orders, setOrders] = useState<Order[]>([]);

  const [search, setSearch] = useState("");
  const [formFilter, setFormFilter] = useState("");
  const [lowStockOnly, setLowStockOnly] = useState(false);

  const [orderCareUnitId, setOrderCareUnitId] = useState("");
  const [orderHistoryCareUnitId, setOrderHistoryCareUnitId] = useState("");
  const [orderItems, setOrderItems] = useState<OrderFormItem[]>([
    { medicationId: "", quantity: 1 },
  ]);
  const [orderNotes, setOrderNotes] = useState("");

  const [medicineForm, setMedicineForm] = useState<MedicationForm>({
    name: "",
    atcCode: "",
    form: "",
    strength: "",
    currentStock: 0,
    minimumStock: 0,
  });

  const [editingMedicationId, setEditingMedicationId] = useState<string | null>(
    null,
  );
  const isEditingMedication = editingMedicationId !== null;

  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const filteredOrders = useMemo(() => {
    if (!orderHistoryCareUnitId) {
      return orders;
    }

    return orders.filter(
      (order) => order.careUnitId === orderHistoryCareUnitId,
    );
  }, [orders, orderHistoryCareUnitId]);

  useEffect(() => {
    loadInitialData();
  }, []);

  async function loadInitialData() {
    setLoading(true);
    setMessage("");

    try {
      await Promise.all([loadMedications(), loadCareUnits(), loadOrders()]);
    } catch {
      setMessage("Could not load data. Make sure the backend API is running.");
    } finally {
      setLoading(false);
    }
  }

  async function loadMedications() {
    const params = new URLSearchParams();

    if (search.trim()) {
      params.append("search", search.trim());
    }

    if (formFilter.trim()) {
      params.append("form", formFilter.trim());
    }

    if (lowStockOnly) {
      params.append("lowStockOnly", "true");
    }

    const response = await fetch(
      `${API_BASE_URL}/medications?${params.toString()}`,
    );

    if (!response.ok) {
      throw new Error("Failed to load medications");
    }

    const data: Medication[] = await response.json();
    setMedications(data);
  }

  async function loadCareUnits() {
    const response = await fetch(`${API_BASE_URL}/care-units`);

    if (!response.ok) {
      throw new Error("Failed to load care units");
    }

    const data: CareUnit[] = await response.json();
    setCareUnits(data);

    if (!orderCareUnitId && data.length > 0) {
      setOrderCareUnitId(data[0].id);
    }
  }

  async function loadOrders() {
    const response = await fetch(`${API_BASE_URL}/orders`);

    if (!response.ok) {
      throw new Error("Failed to load orders");
    }

    const data: Order[] = await response.json();
    setOrders(data);
  }

  function resetMedicationForm() {
    setMedicineForm({
      name: "",
      atcCode: "",
      form: "",
      strength: "",
      currentStock: 0,
      minimumStock: 0,
    });

    setEditingMedicationId(null);
  }

  function startEditMedication(medication: Medication) {
    setMedicineForm({
      name: medication.name,
      atcCode: medication.atcCode,
      form: medication.form,
      strength: medication.strength,
      currentStock: medication.currentStock,
      minimumStock: medication.minimumStock,
    });

    setEditingMedicationId(medication.id);
    setMessage("");
  }

  function cancelEditMedication() {
    resetMedicationForm();
    setMessage("");
  }

  async function submitMedication(event: React.FormEvent) {
    event.preventDefault();
    setMessage("");

    const wasEditing = isEditingMedication;

    try {
      const response = await fetch(
        wasEditing
          ? `${API_BASE_URL}/medications/${editingMedicationId}`
          : `${API_BASE_URL}/medications`,
        {
          method: wasEditing ? "PUT" : "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify(medicineForm),
        },
      );

      if (!response.ok) {
        throw new Error("Failed to save medication");
      }

      resetMedicationForm();
      setMessage(
        wasEditing
          ? "Medicine updated successfully."
          : "Medicine added successfully.",
      );

      await loadMedications();
    } catch {
      setMessage(
        wasEditing ? "Could not update medicine." : "Could not add medicine.",
      );
    }
  }

  async function deleteMedication(id: string) {
    setMessage("");

    try {
      const response = await fetch(`${API_BASE_URL}/medications/${id}`, {
        method: "DELETE",
      });

      if (!response.ok) {
        const text = await response.text();
        setMessage(text || "Could not delete medicine.");
        return;
      }

      if (editingMedicationId === id) {
        resetMedicationForm();
      }

      setMessage("Medicine deleted.");
      await loadMedications();
    } catch {
      setMessage("Could not delete medicine.");
    }
  }

  function updateOrderItem(
    index: number,
    field: keyof OrderFormItem,
    value: string | number,
  ) {
    setOrderItems((currentItems) =>
      currentItems.map((item, itemIndex) =>
        itemIndex === index
          ? {
              ...item,
              [field]: value,
            }
          : item,
      ),
    );
  }

  function addOrderItem() {
    setOrderItems((currentItems) => [
      ...currentItems,
      { medicationId: "", quantity: 1 },
    ]);
  }

  function removeOrderItem(index: number) {
    setOrderItems((currentItems) => {
      if (currentItems.length === 1) {
        return currentItems;
      }

      return currentItems.filter((_, itemIndex) => itemIndex !== index);
    });
  }

  async function createOrder(event: React.FormEvent) {
    event.preventDefault();
    setMessage("");

    if (!orderCareUnitId) {
      setMessage("Please select a care unit.");
      return;
    }

    const validItems = orderItems.filter(
      (item) => item.medicationId && item.quantity > 0,
    );

    if (validItems.length === 0) {
      setMessage("Please add at least one medicine to the order.");
      return;
    }

    try {
      const response = await fetch(`${API_BASE_URL}/orders`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          careUnitId: orderCareUnitId,
          notes: orderNotes,
          items: validItems,
        }),
      });

      if (!response.ok) {
        throw new Error("Failed to create order");
      }

      setOrderItems([{ medicationId: "", quantity: 1 }]);
      setOrderNotes("");
      setMessage("Order created as Draft.");
      await loadOrders();
    } catch {
      setMessage("Could not create order.");
    }
  }

  async function updateOrderStatus(order: Order) {
    const nextStatus = getNextStatus(order.status);

    if (!nextStatus) {
      return;
    }

    setMessage("");

    try {
      const response = await fetch(
        `${API_BASE_URL}/orders/${order.id}/status`,
        {
          method: "PUT",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({ status: nextStatus }),
        },
      );

      if (!response.ok) {
        const text = await response.text();
        setMessage(text || "Could not update order status.");
        return;
      }

      setMessage(`Order moved to ${nextStatus}.`);

      await Promise.all([loadOrders(), loadMedications()]);
    } catch {
      setMessage("Could not update order status.");
    }
  }

  function getNextStatus(status: OrderStatus): OrderStatus | null {
    if (status === "Draft") return "Sent";
    if (status === "Sent") return "Confirmed";
    if (status === "Confirmed") return "Delivered";
    return null;
  }

  return (
    <main className="app">
      <header className="hero">
        <div>
          <p className="eyebrow">MediTrack</p>
          <h1>Medicine inventory and order management</h1>
          <p className="hero-text">
            A lightweight internal tool for managing medicines, care-unit
            orders, stock levels and delivery status.
          </p>
        </div>

        <div className="hero-card">
          <span>Total medicines</span>
          <strong>{medications.length}</strong>
          <small>
            {medications.filter((m) => m.isBelowMinimumStock).length} below
            minimum stock
          </small>
        </div>
      </header>

      {loading && <div className="notice">Loading data...</div>}
      {message && <div className="notice">{message}</div>}

      <section className="grid">
        <div className="panel large">
          <div className="panel-header">
            <div>
              <h2>Medicine register</h2>
              <p>Search, filter and monitor current stock levels.</p>
            </div>
          </div>

          <div className="filters">
            <input
              placeholder="Search by name or ATC code"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />

            <input
              placeholder="Filter by form, e.g. Tablett"
              value={formFilter}
              onChange={(event) => setFormFilter(event.target.value)}
            />

            <label className="checkbox">
              <input
                type="checkbox"
                checked={lowStockOnly}
                onChange={(event) => setLowStockOnly(event.target.checked)}
              />
              Low stock only
            </label>

            <button type="button" onClick={loadMedications}>
              Apply
            </button>
          </div>

          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Name</th>
                  <th>ATC</th>
                  <th>Form</th>
                  <th>Strength</th>
                  <th>Stock</th>
                  <th>Minimum</th>
                  <th>Status</th>
                  <th></th>
                </tr>
              </thead>

              <tbody>
                {medications.map((medication) => (
                  <tr key={medication.id}>
                    <td>{medication.name}</td>
                    <td>{medication.atcCode}</td>
                    <td>{medication.form}</td>
                    <td>{medication.strength}</td>
                    <td>{medication.currentStock}</td>
                    <td>{medication.minimumStock}</td>
                    <td>
                      {medication.isBelowMinimumStock ? (
                        <span className="badge danger">Low stock</span>
                      ) : (
                        <span className="badge success">OK</span>
                      )}
                    </td>
                    <td>
                      <button
                        type="button"
                        className="ghost"
                        onClick={() => startEditMedication(medication)}
                      >
                        Edit
                      </button>

                      <button
                        type="button"
                        className="ghost danger-text"
                        onClick={() => deleteMedication(medication.id)}
                      >
                        Delete
                      </button>
                    </td>
                  </tr>
                ))}

                {medications.length === 0 && (
                  <tr>
                    <td colSpan={8}>No medicines found.</td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        </div>

        <div className="panel">
          <h2>{isEditingMedication ? "Edit medicine" : "Add medicine"}</h2>
          <p>
            {isEditingMedication
              ? "Update the selected medicine in the local register."
              : "Add a new medicine to the local register."}
          </p>

          <form className="form" onSubmit={submitMedication}>
            <input
              placeholder="Name"
              value={medicineForm.name}
              onChange={(event) =>
                setMedicineForm({ ...medicineForm, name: event.target.value })
              }
              required
            />

            <input
              placeholder="ATC code"
              value={medicineForm.atcCode}
              onChange={(event) =>
                setMedicineForm({
                  ...medicineForm,
                  atcCode: event.target.value,
                })
              }
              required
            />

            <input
              placeholder="Form"
              value={medicineForm.form}
              onChange={(event) =>
                setMedicineForm({ ...medicineForm, form: event.target.value })
              }
              required
            />

            <input
              placeholder="Strength"
              value={medicineForm.strength}
              onChange={(event) =>
                setMedicineForm({
                  ...medicineForm,
                  strength: event.target.value,
                })
              }
              required
            />

            <input
              type="number"
              placeholder="Current stock"
              value={medicineForm.currentStock}
              onChange={(event) =>
                setMedicineForm({
                  ...medicineForm,
                  currentStock: Number(event.target.value),
                })
              }
              min={0}
              required
            />

            <input
              type="number"
              placeholder="Minimum stock"
              value={medicineForm.minimumStock}
              onChange={(event) =>
                setMedicineForm({
                  ...medicineForm,
                  minimumStock: Number(event.target.value),
                })
              }
              min={0}
              required
            />

            <div className="form-actions">
              <button type="submit">
                {isEditingMedication ? "Save changes" : "Add medicine"}
              </button>

              {isEditingMedication && (
                <button
                  type="button"
                  className="secondary"
                  onClick={cancelEditMedication}
                >
                  Cancel
                </button>
              )}
            </div>
          </form>
        </div>
      </section>

      <section className="grid">
        <div className="panel">
          <h2>Create order</h2>
          <p>Create a draft order for one care unit.</p>

          <form className="form" onSubmit={createOrder}>
            <label>
              Care unit
              <select
                value={orderCareUnitId}
                onChange={(event) => setOrderCareUnitId(event.target.value)}
              >
                {careUnits.map((careUnit) => (
                  <option key={careUnit.id} value={careUnit.id}>
                    {careUnit.name}
                  </option>
                ))}
              </select>
            </label>

            <div className="order-items-editor">
              <div className="order-items-header">
                <strong>Medicines in this order</strong>
                <button
                  type="button"
                  className="secondary small"
                  onClick={addOrderItem}
                >
                  Add row
                </button>
              </div>

              {orderItems.map((item, index) => (
                <div className="order-item-row" key={index}>
                  <label>
                    Medicine
                    <select
                      value={item.medicationId}
                      onChange={(event) =>
                        updateOrderItem(
                          index,
                          "medicationId",
                          event.target.value,
                        )
                      }
                    >
                      <option value="">Select medicine</option>
                      {medications.map((medication) => (
                        <option key={medication.id} value={medication.id}>
                          {medication.name} - {medication.strength}
                        </option>
                      ))}
                    </select>
                  </label>

                  <label>
                    Quantity
                    <input
                      type="number"
                      min={1}
                      value={item.quantity}
                      onChange={(event) =>
                        updateOrderItem(
                          index,
                          "quantity",
                          Number(event.target.value),
                        )
                      }
                    />
                  </label>

                  {orderItems.length > 1 && (
                    <button
                      type="button"
                      className="ghost danger-text"
                      onClick={() => removeOrderItem(index)}
                    >
                      Remove
                    </button>
                  )}
                </div>
              ))}
            </div>

            <label>
              Notes
              <textarea
                value={orderNotes}
                onChange={(event) => setOrderNotes(event.target.value)}
                placeholder="Optional notes"
              />
            </label>

            <button type="submit">Create draft order</button>
          </form>
        </div>

        <div className="panel large">
          <div className="panel-header">
            <div>
              <h2>Order history</h2>
              <p>Follow orders per care unit and update their status.</p>
            </div>

            <select
              value={orderHistoryCareUnitId}
              onChange={(event) =>
                setOrderHistoryCareUnitId(event.target.value)
              }
            >
              <option value="">All care units</option>
              {careUnits.map((careUnit) => (
                <option key={careUnit.id} value={careUnit.id}>
                  {careUnit.name}
                </option>
              ))}
            </select>
          </div>

          <div className="orders">
            {filteredOrders.map((order) => {
              const nextStatus = getNextStatus(order.status);

              return (
                <article className="order-card" key={order.id}>
                  <div className="order-top">
                    <div>
                      <strong>{order.careUnitName}</strong>
                      <small>
                        {new Date(order.createdAtUtc).toLocaleString()}
                      </small>
                    </div>

                    <span className="badge">{order.status}</span>
                  </div>

                  {order.notes && <p>{order.notes}</p>}

                  <ul>
                    {order.items.map((item) => (
                      <li key={item.medicationId}>
                        {item.medicationName} ({item.strength}) ×{" "}
                        {item.quantity}
                      </li>
                    ))}
                  </ul>

                  {nextStatus ? (
                    <button
                      type="button"
                      onClick={() => updateOrderStatus(order)}
                    >
                      Move to {nextStatus}
                    </button>
                  ) : (
                    <span className="badge success">Delivered</span>
                  )}
                </article>
              );
            })}

            {filteredOrders.length === 0 && <p>No orders found.</p>}
          </div>
        </div>
      </section>
    </main>
  );
}

export default App;
