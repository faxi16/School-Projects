#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>

#define MAX_TOKEN_LEN 100  // Maximum token length

// List of reserved keywords
const char *keywords[] = {"number", "write", "repeat", "times", "newline", "and", NULL};
// List of recognized operators
const char *operators[] = {":=", "+=", "-=", NULL};

// Check if a word is a keyword
int isKeyword(const char *word) {
    for (int i = 0; keywords[i]; i++) {
        if (strcmp(keywords[i], word) == 0)
            return 1;
    }
    return 0;
}

// Check if a word is an operator
int isOperator(const char *word) {
    for (int i = 0; operators[i]; i++) {
        if (strcmp(operators[i], word) == 0)
            return 1;
    }
    return 0;
}

// Check if a word is a valid identifier
int isIdentifier(const char *word) {
    if (!isalpha(word[0])) return 0;
    for (int i = 1; word[i]; i++) {
        if (!isalnum(word[i]) && word[i] != '_') return 0;
    }
    return strlen(word) <= 20;
}

// Check if a word is a valid integer
int isInt(const char *word) {
    if (word[0] == '-') word++;
    if (!*word) return 0;
    while (*word) {
        if (!isdigit(*word)) return 0;
        word++;
    }
    return 1;
}

// Process the input file for lexical analysis
void processFile(const char *inputFileName) {
    char line[1024], token[MAX_TOKEN_LEN];
    int in_comment = 0;

    // Generate output file name
    char outputFileName[100];
    snprintf(outputFileName, sizeof(outputFileName), "%.*s.lx", (int)(strrchr(inputFileName, '.') - inputFileName), inputFileName);

    FILE *in = fopen(inputFileName, "r");
    FILE *out = fopen(outputFileName, "w");

    if (!in || !out) {
        printf("file does not opened.\n");  // File could not be opened
        exit(1);
    }

    // Read input file line by line
    while (fgets(line, sizeof(line), in)) {
        char *p = line;

        // Process each character in the line
        while (*p) {

            // Check for start of comment
            if (!in_comment && *p == '*') {
                in_comment = 1;
                p++;
                continue;
            }

            // Inside comment: skip until end of comment
            if (in_comment) {
                while (*p && *p != '*') p++;
                if (*p == '*') {
                    in_comment = 0;
                    p++;
                }
                if (in_comment) {
                    in_comment = 0;
                    fprintf(stderr, "Error: comment unclosed.\n");  // Error: comment not closed
                }
                continue;
            }

            // Skip whitespace
            if (isspace(*p)) {
                p++;
                continue;
            }

            // Handle end of line symbol
            if (*p == ';') {
                fprintf(out, "EndOfLine\n");
                p++;
                continue;
            }

            // Handle block delimiters
            if (*p == '{') {
                fprintf(out, "OpenBlock\n");
                p++;
                continue;
            }
            if (*p == '}') {
                fprintf(out, "CloseBlock\n");
                p++;
                continue;
            }

            // Handle string constants
            if (*p == '"') {
                p++;
                fprintf(out, "StringConstant(\"");
                while (*p && *p != '"') {
                    fputc(*p, out);
                    p++;
                }
                if (*p == '"') {
                    fprintf(out, "\")\n");
                    p++;
                } else {
                    fprintf(stderr, "Error: string Unclosed.\n");  // Error: string not closed
                }
                continue;
            }

            // Handle negative integers
            if (*p == '-' && isdigit(*(p + 1))) {
                int i = 0;
                token[i++] = *p++;
                while (*p && isdigit(*p) && i < MAX_TOKEN_LEN - 1) {
                    token[i++] = *p++;
                }
                token[i] = '\0';
                fprintf(out, "IntConstant(%s)\n", token);
                continue;
            }

            // Handle operators
            if (strncmp(p, ":=", 2) == 0 || strncmp(p, "+=", 2) == 0 || strncmp(p, "-=", 2) == 0) {
                fprintf(out, "Operator(%c=)\n", *p);
                p += 2;
                continue;
            }

            // Extract tokens (identifiers, keywords, etc.)
            int i = 0;
            while (*p && !isspace(*p) && *p != ';' && *p != '"' &&  *p != '*' && *p != '+' && *p != '-' && *p != ':' && *p != '{' && *p != '}' && i < MAX_TOKEN_LEN - 1) {
                token[i++] = *p;
                p++;
            }
            token[i] = '\0';

            if (i == 0) {
                // Handle unknown characters
                if (*p && !isspace(*p)) {
                    fprintf(stderr, "Error: unrecognized character  '%c'\n", *p);  // Error: unrecognized character
                    p++;
                }
                continue;
            }

            // Check and classify token
            if (isKeyword(token)) {
                fprintf(out, "Keyword(%s)\n", token);
            } else if (isInt(token)) {
                fprintf(out, "IntConstant(%s)\n", token);
            } else if (isIdentifier(token)) {
                fprintf(out, "Identifier(%s)\n", token);
            } else {
                fprintf(stderr, "Error: unrecognized token: %s\n", token);  // Error: invalid token
            }
        }
    }

    fclose(in);
    fclose(out);
    printf("Lexical analysis finished: %s\n", outputFileName);  // Lexical analysis completed

}

// Entry point
int main(int argc, char *argv[]) {
    if (argc != 2) {
        printf("Kullanım: %s <dosya.plus>\n", argv[0]);  // Usage: <program> <filename.plus>
        return 1;
    }
    processFile(argv[1]);
    return 0;
}
