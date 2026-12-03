extern "C" {
unsigned char coreutils_data_2478b8[8] = {0x9a, 0x99, 0x99, 0x99, 0x99, 0x99, 0xb9, 0x3f};
unsigned char coreutils_data_247988[8] = {0x7c, 0x14, 0xae, 0x47, 0xe1, 0x7a, 0x84, 0x3f};
unsigned char coreutils_data_1c2c48[8] = {0x39, 0x9d, 0x52, 0xa2, 0x46, 0xdf, 0x91, 0x3f};
unsigned char coreutils_data_1d7dc0[8] = {0x1a, 0x27, 0x17, 0x92, 0xbf, 0x15, 0x90, 0x3f};
unsigned char coreutils_data_1d8030[8] = {0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf8, 0x7f};
unsigned char coreutils_data_1c2df8[8] = {0xf8, 0xc1, 0x63, 0x1a, 0xdc, 0xa5, 0x4c, 0x40};
unsigned char coreutils_data_1d7ea0[8] = {0x4c, 0x49, 0x8b, 0xab, 0xbb, 0xd4, 0x4f, 0x40};

double color_resolution(void) { return *(const double*)coreutils_data_2478b8; }
double color_resolution_square(void) { return *(const double*)coreutils_data_247988; }
double deg_to_rad(double value) { return value * *(const double*)coreutils_data_1c2c48; }
double grad_to_rad(double value) { return value * *(const double*)coreutils_data_1d7dc0; }
double pro_get_nan(void) { return *(const double*)coreutils_data_1d8030; }
double rad_to_deg(double value) { return value * *(const double*)coreutils_data_1c2df8; }
double rad_to_grad(double value) { return value * *(const double*)coreutils_data_1d7ea0; }
}
