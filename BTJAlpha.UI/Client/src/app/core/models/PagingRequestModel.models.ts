
export interface PagingRequestModel  {
    pageNumber: number | 1;
    pageSize: number | 10;
    stringSearch?: string;
    sortOrder?: string;
    sortColumn?: string;
    clientId?: string | null;
    projectId?: string | null;
    search?: string | null;
    status?: number | null;
}

export interface PagingResponseModel {
    currentPage: number|0;
    totalPages: number|0;
    totalCount: number|0;
    pageSize: number|0;
    hasPreviousPage: boolean|false;
    hasNextPage: boolean|false;
    startIndex: number|0;
    endIndex: number|0;
}

export interface DashboardPagingRequest{
    pageNumber: number | 1;
    pageSize: number | 10;
    stringSearch?: string;
    sortOrder?: string;
    sortColumn?: string;
    siteIds?: [];
    buildingIds? : [];
    from? : null;
    to? : null;
}

export interface DashboardFilters{
    siteIds?: [];
    buildingIds? : [];
    from? : null;
    to? : null;
}

export interface PDFmodel{
    clientId?: string | null; 
    isGstIncluded : boolean;
}