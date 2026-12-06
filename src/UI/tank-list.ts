interface TankRow {
  tankId: number;
  serialNumber: string;
  capacityLitres: number;
  lastReadingUtc: string | null;
}

export function renderTankList(container: HTMLElement, tanks: TankRow[]): void {
  const table = document.createElement("table");
  table.className = "tank-list";
  for (const tank of tanks) {
    const row = table.insertRow();
    row.insertCell().textContent = tank.serialNumber;
    row.insertCell().textContent = tank.capacityLitres.toFixed(2);
    row.insertCell().textContent = tank.lastReadingUtc ?? "never";
  }
  container.replaceChildren(table);
}
