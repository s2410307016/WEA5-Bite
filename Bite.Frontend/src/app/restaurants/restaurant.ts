export interface CoordinatesDto {
  latitude: number;
  longitude: number;
}

export interface AddressDto {
  id: number;
  country: string;
  street: string;
  streetNumber: string;
  city: string;
  postalCode: string;
  coordinates: CoordinatesDto;
}

export interface RestaurantDto {
  id: number;
  name: string;
  phone: string | null;
  email: string;
  webhookUrl: string;
  imageUrl: string | null;
  address: AddressDto;
}
