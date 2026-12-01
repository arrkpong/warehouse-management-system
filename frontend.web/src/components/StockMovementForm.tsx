import { useState } from "react";
import type { SubmitEvent } from "react";
import type { Product, StockMovementInput, StockMovementType } from "../types";

type StockMovementFormProps = {
  products: Product[];
  disabled: boolean;
  onSubmit: (
    type: StockMovementType,
    movement: StockMovementInput,
  ) => Promise<boolean>;
};

export function StockMovementForm({
  products,
  disabled,
  onSubmit,
}: StockMovementFormProps) {
  const [productId, setProductId] = useState("");
  const [type, setType] = useState<StockMovementType>("in");
  const [quantity, setQuantity] = useState("");
  const [note, setNote] = useState("");

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();

    // Browser form values are strings; convert IDs and quantities to numbers
    // before sending the request to the API.
    const saved = await onSubmit(type, {
      productId: Number(productId),
      quantity: Number(quantity),
      note,
    });

    // Retain the form values after an error; clear them only after success.
    if (!saved) return;
    setQuantity("");
    setNote("");
  }

  return (
    <section>
      <h2>Stock Movement</h2>
      <form onSubmit={handleSubmit}>
        <fieldset disabled={disabled}>
          <label>
            Product
            <select
              value={productId}
              onChange={(event) => setProductId(event.target.value)}
              required
            >
              <option value="">Select product</option>
              {products.map((product) => (
                <option key={product.id} value={product.id}>
                  {product.sku} - {product.name} ({product.quantity}{" "}
                  {product.unit})
                </option>
              ))}
            </select>
          </label>

          <label>
            Movement Type
            <select
              value={type}
              onChange={(event) =>
                setType(event.target.value as StockMovementType)
              }
            >
              <option value="in">Stock In</option>
              <option value="out">Stock Out</option>
            </select>
          </label>

          <label>
            Quantity
            <input
              type="number"
              min={1}
              max={2147483647}
              step={1}
              value={quantity}
              onChange={(event) => setQuantity(event.target.value)}
              placeholder="Enter quantity"
              required
            />
          </label>

          <label>
            Note
            <input
              value={note}
              onChange={(event) => setNote(event.target.value)}
              placeholder="Optional note"
              maxLength={500}
            />
          </label>

          <button type="submit" disabled={products.length === 0}>
            Save Transaction
          </button>
        </fieldset>
      </form>
    </section>
  );
}
