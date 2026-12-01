import { useEffect, useState } from "react";
import "./App.css";
import {
  createProduct,
  deleteProduct,
  loadWarehouse,
  moveStock,
  updateProduct,
} from "./api/warehouse";
import { InventoryTable } from "./components/InventoryTable";
import { ProductForm } from "./components/ProductForm";
import { StockMovementForm } from "./components/StockMovementForm";
import { TransactionHistory } from "./components/TransactionHistory";
import type {
  Product,
  ProductInput,
  StockMovementInput,
  StockMovementType,
  WarehouseData,
} from "./types";

type Status = {
  kind: "success" | "error";
  message: string;
};

const emptyWarehouse: WarehouseData = {
  products: [],
  transactions: [],
};

function getErrorMessage(error: unknown) {
  return error instanceof Error ? error.message : "Request failed.";
}

function App() {
  // App owns the shared warehouse data; child components only render forms
  // and tables and report user actions back through callbacks.
  const [warehouse, setWarehouse] = useState(emptyWarehouse);
  const [busy, setBusy] = useState(true);
  const [status, setStatus] = useState<Status | null>(null);
  const [editingProduct, setEditingProduct] = useState<Product | null>(null);

  useEffect(() => {
    // Load products and transaction history when the page opens. The active
    // flag prevents state updates if the component unmounts before the request ends.
    let active = true;

    async function initialize() {
      try {
        const data = await loadWarehouse();
        if (active) setWarehouse(data);
      } catch (error) {
        if (active) {
          setStatus({ kind: "error", message: getErrorMessage(error) });
        }
      } finally {
        if (active) setBusy(false);
      }
    }

    void initialize();
    return () => {
      active = false;
    };
  }, []);

  // Reuse one save flow for product and stock actions: show loading state,
  // display errors, and reload the shared data after a successful write.
  async function save(action: () => Promise<void>) {
    setBusy(true);
    setStatus(null);

    try {
      await action();
      setStatus({ kind: "success", message: "Saved successfully." });

      try {
        // The write may succeed even if this follow-up read fails, so report
        // that case separately instead of claiming the write itself failed.
        setWarehouse(await loadWarehouse());
      } catch {
        setStatus({
          kind: "error",
          message: "Saved, but unable to refresh data. Reload the page.",
        });
      }

      return true;
    } catch (error) {
      setStatus({ kind: "error", message: getErrorMessage(error) });
      return false;
    } finally {
      setBusy(false);
    }
  }

  async function handleSaveProduct(input: ProductInput) {
    // Reuse the same form for create and update, selecting the API by its mode.
    const action = editingProduct
      ? () => updateProduct(editingProduct.id, input)
      : () => createProduct(input);
    const saved = await save(action);

    if (saved) setEditingProduct(null);
    return saved;
  }

  function handleStockMovement(
    type: StockMovementType,
    movement: StockMovementInput,
  ) {
    return save(() => moveStock(type, movement));
  }

  function handleDeleteProduct(id: number) {
    if (window.confirm("Delete this product?")) {
      void save(() => deleteProduct(id));
    }
  }

  return (
    <main className="container">
      <header>
        <h1>Mini Warehouse</h1>
        <p>Warehouse Management System</p>
      </header>

      {busy && <p>Processing...</p>}
      {status && <p className={status.kind}>{status.message}</p>}

      <div className="forms">
        <ProductForm
          key={editingProduct?.id ?? "new"}
          product={editingProduct}
          disabled={busy}
          onSubmit={handleSaveProduct}
          onCancel={() => setEditingProduct(null)}
        />
        <StockMovementForm
          products={warehouse.products}
          disabled={busy}
          onSubmit={handleStockMovement}
        />
      </div>

      <InventoryTable
        products={warehouse.products}
        onEdit={setEditingProduct}
        onDelete={handleDeleteProduct}
      />
      <TransactionHistory transactions={warehouse.transactions} />
    </main>
  );
}

export default App;
