export type ApiResponse<T> = {
  data: T;
};

export type PagedResponse<T> = ApiResponse<T[]> & {
  meta: {
    page: number;
    pageSize: number;
    total: number;
  };
};

export type ApiErrorDetail = {
  field: string;
  message: string;
};

export type ApiErrorPayload = {
  code: string;
  message: string;
  details: ApiErrorDetail[];
};

export type ApiErrorResponse = {
  error: ApiErrorPayload;
};
