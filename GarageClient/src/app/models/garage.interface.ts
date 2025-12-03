export interface Garage {
  id?: number; // Optional because Gov API data doesn't have our DB ID
  misparMosach: number;
  shemMosach: string;
  shemYishuv: string;
  ktovet: string;
  mikud: string;
  telefon: string;
  sugMosach: string;
  miktzoa: string;
  menahelMiktzoa: string;
  rashamHavarot: number;
}