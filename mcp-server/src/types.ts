export interface Installation {
  id: string;
  ownerId: string | null;
  technicianId: string | null;
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  installationDate: string;
  ratedPowerKw: number;
  electricityPrice: number | null;
}

export interface ProductionPoint {
  start: string;
  actualKwh: number;
  expectedKwh: number | null;
}

export interface ProductionComparison {
  period: string;
  points: ProductionPoint[];
  deviationPercent: number | null;
  warning: string | null;
}

export interface Savings {
  pricePerKwh: number | null;
  day: number | null;
  month: number | null;
  year: number | null;
  total: number | null;
}
