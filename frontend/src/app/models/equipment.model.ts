export interface Equipment {
  id: number;
  name: string;
  category: string;
  location: string;
  status: 'Active' | 'Maintenance' | 'Decommissioned' | string;
  installedDate: string;
  lastInspectionDate?: string | null;
}

export interface EquipmentDto {
  name: string;
  category: string;
  location: string;
  status: string;
  installedDate: string;
  lastInspectionDate?: string | null;
}
