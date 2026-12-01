import type {
  Product,
  ProductInput,
  StockMovementInput,
  StockMovementType,
  StockTransaction,
  WarehouseData,
} from "../types";

type ApiError = {
  message?: string;
  title?: string;
};

async function getErrorMessage(response: Response) {
  // The API may return either a custom { message } response or ProblemDetails
  // with a { title }; use a fallback if the response body is not JSON.
  const error = (await response.json().catch(() => null)) as ApiError | null;
  return error?.message || error?.title || "Request failed.";
}

async function sendJson(method: "POST" | "PUT", url: string, body: unknown) {
  const response = await fetch(url, {
    method,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(body),
  });

  if (!response.ok) {
    throw new Error(await getErrorMessage(response));
  }
}

export async function loadWarehouse(): Promise<WarehouseData> {
  // These requests are independent, so fetch both in parallel when loading
  // or refreshing the page.
  const [productsResponse, transactionsResponse] = await Promise.all([
    fetch("/api/products"),
    fetch("/api/stock/transactions"),
  ]);

  if (!productsResponse.ok) {
    throw new Error(await getErrorMessage(productsResponse));
  }

  if (!transactionsResponse.ok) {
    throw new Error(await getErrorMessage(transactionsResponse));
  }

  const [products, transactions] = await Promise.all([
    productsResponse.json() as Promise<Product[]>,
    transactionsResponse.json() as Promise<StockTransaction[]>,
  ]);

  return { products, transactions };
}

export function createProduct(input: ProductInput) {
  return sendJson("POST", "/api/products", input);
}

export function updateProduct(id: number, input: ProductInput) {
  return sendJson("PUT", `/api/products/${id}`, input);
}

export async function deleteProduct(id: number) {
  const response = await fetch(`/api/products/${id}`, { method: "DELETE" });
  if (!response.ok) {
    throw new Error(await getErrorMessage(response));
  }
}

export function moveStock(type: StockMovementType, input: StockMovementInput) {
  return sendJson("POST", `/api/stock/${type}`, input);
}
