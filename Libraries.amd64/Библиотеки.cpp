#include <memory.h>
#include <cstdint>

extern "C" __declspec(dllexport) void Установить_Память(void * Адрес, char Значение, uint64_t Длина)
{
	memset(
		Адрес,    // void * dest
		Значение, // int c
		Длина     // size_t count
	);
}
