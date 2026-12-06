export interface TankReadingRow {
  tankReadingId: number;
  levelLitres: number;
  takenUtc: string;
  takenBy: string;
}

export async function loadTankReadings(tankId: number): Promise<TankReadingRow[]> {
  const response = await fetch(`/api/tanks/${tankId}/readings`);
  if (!response.ok) {
    throw new Error(`Could not load readings for tank ${tankId}: ${response.status}`);
  }
  return (await response.json()) as TankReadingRow[];
}

export function renderTankReadings(container: HTMLElement, readings: TankReadingRow[]): void {
  const list = document.createElement("ol");
  list.className = "tank-readings";
  for (const reading of readings) {
    const item = document.createElement("li");
    item.textContent = `${reading.levelLitres.toFixed(2)} L, ${reading.takenUtc} by ${reading.takenBy}`;
    list.appendChild(item);
  }
  container.replaceChildren(list);
}
