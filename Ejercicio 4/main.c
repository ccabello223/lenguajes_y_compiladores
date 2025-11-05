#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>

typedef struct {
    char palabra[20];
    char traduccion[30];
} Traduccion;

int main() {
    // Tabla de traducciones
    Traduccion tabla[] = {
        {"int", "entero"}, {"float", "flotante"}, {"char", "caracter"},
        {"if", "si"}, {"else", "sino"}, {"for", "para"}, {"while", "mientras"},
        {"do", "hacer"}, {"return", "retornar"}, {"void", "vacio"},
        {"switch", "seleccionar"}, {"case", "caso"}, {"break", "romper"},
        {"continue", "continuar"}, {"struct", "estructura"},
        {"typedef", "definir_tipo"}, {"const", "constante"},
        {"static", "estatico"}, {"unsigned", "sin_signo"},
        {"signed", "con_signo"}, {"long", "largo"}, {"short", "corto"}, {"main", "principal"}
    };
    int n = sizeof(tabla) / sizeof(tabla[0]);

    char nombreArchivo[100];
    printf("Ingrese el nombre del archivo C: ");
    scanf("%s", nombreArchivo);

    FILE *f = fopen(nombreArchivo, "r");
    if (!f) {
        printf("Error al abrir el archivo.\n");
        return 1;
    }

    // Determinar tamaño del archivo
    fseek(f, 0, SEEK_END);
    long tam = ftell(f);
    rewind(f);

    // Reservar memoria dinámica
    char *codigo = (char *)malloc(tam + 1);
    if (!codigo) {
        printf("Error de memoria.\n");
        fclose(f);
        return 1;
    }

    fread(codigo, 1, tam, f);
    codigo[tam] = '\0';
    fclose(f);

    // Analizar palabra por palabra
    char *token = strtok(codigo, " \t\n(){};,+-*/<>=!&|[]");

    FILE *out = fopen("traduccion.txt", "w");
    if (!out) {
        printf("Error creando traduccion.txt\n");
        free(codigo);
        return 1;
    }

    while (token != NULL) {
        int encontrado = 0;
        for (int i = 0; i < n; i++) {
            if (strcmp(token, tabla[i].palabra) == 0) {
                fprintf(out, "%s ", tabla[i].traduccion);
                encontrado = 1;
                break;
            }
        }

        if (!encontrado)
            fprintf(out, "%s ", token);

        token = strtok(NULL, " \t\n(){};,+-*/<>=!&|[]");
    }

    fclose(out);
    printf("Traducción generada en 'traduccion.txt'.\n");

    free(codigo);
    return 0;
}
