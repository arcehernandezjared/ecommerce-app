export interface IAuthRespuesta {
  token: string;
  expiraEn: string;
  usuarioId: number;
  correo: string;
  rol: 'Admin' | 'Cliente';
  clienteId: number | null;
  nombre: string;
}

export interface IRegistro {
  nombre: string;
  apellidos: string;
  correo: string;
  telefono?: string;
  password: string;
}

export interface ILogin {
  correo: string;
  password: string;
}
