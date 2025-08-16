//*****************************************************************************
//**  1323. Maximum 69 Number                                       leetcode **
//*****************************************************************************

int maximum69Number (int num) {
//*****************************************************************************
//**  Convert to string, replace '6' with '9' and convert back               **
//*****************************************************************************

    /*
    char s[20];
    sprintf(s, "%d", num);
    
    for (int i = 0; s[i] != '\0'; i++)
    {
        if (s[i] == '6')
        {
            s[i] = '9';
            break;
        }
    }
    
    int retval = atoi(s);
    return retval;
}
*/

//*****************************************************************************
//** Bitwise solution (no strings attached)                                  **
//*****************************************************************************

    int retval = num;
    int pos = -1;  
    int temp = num;
    int pow10 = 1;

    while (temp > 0)
    {
        int digit = temp % 10;
        if (digit == 6)
        {
            pos = pow10; 
        }
        temp /= 10;
        pow10 *= 10;
    }

    if (pos != -1)
    {
        retval += 3 * pos;
    }

    return retval;
}