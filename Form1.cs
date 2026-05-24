namespace Calculator;

public partial class Form1 : Form
{
    private string _expression = "";
    private string _currentInput = "";
    private bool _waitingForOperand = true;
    private bool _justEvaluated;
    private int _parenBalance;

    public Form1()
    {
        InitializeComponent();
        this.KeyPreview = true;
        this.KeyDown += Form1_KeyDown;
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.D0: case Keys.NumPad0: HandleDigit("0"); break;
            case Keys.D1: case Keys.NumPad1: HandleDigit("1"); break;
            case Keys.D2: case Keys.NumPad2: HandleDigit("2"); break;
            case Keys.D3: case Keys.NumPad3: HandleDigit("3"); break;
            case Keys.D4: case Keys.NumPad4: HandleDigit("4"); break;
            case Keys.D5: case Keys.NumPad5: HandleDigit("5"); break;
            case Keys.D6: case Keys.NumPad6: HandleDigit("6"); break;
            case Keys.D7: case Keys.NumPad7: HandleDigit("7"); break;
            case Keys.D8: case Keys.NumPad8: HandleDigit("8"); break;
            case Keys.D9: case Keys.NumPad9: HandleDigit("9"); break;
            case Keys.Decimal: case Keys.OemPeriod: HandleDigit("."); break;
            case Keys.Add: HandleOperator('+'); break;
            case Keys.Subtract: HandleOperator('-'); break;
            case Keys.Multiply: HandleOperator('*'); break;
            case Keys.Divide: case Keys.Oem2: HandleOperator('/'); break;
            case Keys.OemOpenBrackets: HandleParen("("); break;
            case Keys.OemCloseBrackets: HandleParen(")"); break;
            case Keys.Enter: BtnEquals_Click(this, EventArgs.Empty); break;
            case Keys.Escape: BtnClear_Click(this, EventArgs.Empty); break;
            case Keys.Back: HandleBackspace(); break;
        }
        e.Handled = true;
    }

    private void BtnDigit_Click(object? sender, EventArgs e)
    {
        if (sender is Button btn)
            HandleDigit(btn.Text);
    }

    private void HandleDigit(string digit)
    {
        if (_justEvaluated)
        {
            _expression = "";
            _currentInput = "";
            _waitingForOperand = true;
            _justEvaluated = false;
            _parenBalance = 0;
        }

        if (digit == ".")
        {
            if (_waitingForOperand)
            {
                _currentInput = "0.";
                _waitingForOperand = false;
                UpdateDisplay();
                return;
            }
            if (_currentInput.Contains("."))
                return;
        }

        if (_waitingForOperand)
        {
            _currentInput = "";
            _waitingForOperand = false;
        }

        if (digit == "0" && _currentInput == "0")
            return;

        if (_currentInput == "0" && digit != ".")
            _currentInput = digit;
        else
            _currentInput += digit;

        UpdateDisplay();
    }

    private void BtnParen_Click(object? sender, EventArgs e)
    {
        if (sender is Button btn)
            HandleParen(btn.Text);
    }

    private void HandleParen(string paren)
    {
        if (_justEvaluated && paren == "(")
        {
            _expression = "";
            _currentInput = "";
            _waitingForOperand = true;
            _justEvaluated = false;
            _parenBalance = 0;
        }
        else if (_justEvaluated && paren == ")")
        {
            return;
        }

        if (paren == "(")
        {
            if (!_waitingForOperand && _currentInput != "")
            {
                _expression += _currentInput + "×";
                _currentInput = "";
                _waitingForOperand = true;
            }
            _expression += "(";
            _parenBalance++;
            _waitingForOperand = true;
        }
        else
        {
            if (_parenBalance <= 0)
                return;

            if (!_waitingForOperand && _currentInput != "")
            {
                _expression += _currentInput;
                _currentInput = "";
            }
            _expression += ")";
            _parenBalance--;
            _waitingForOperand = false;
        }
        UpdateDisplay();
    }

    private void BtnOperator_Click(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            char op = btn.Text switch
            {
                "+" => '+',
                "−" => '-',
                "×" => '*',
                "÷" => '/',
                _ => '+'
            };
            HandleOperator(op);
        }
    }

    private void HandleOperator(char op)
    {
        if (_justEvaluated)
        {
            string[] parts = _expression.Split('=');
            if (parts.Length >= 2 && double.TryParse(parts[^1].Trim(), out double prevResult))
            {
                _expression = FormatNumber(prevResult);
            }
            else
            {
                _expression = "";
            }
            _currentInput = "";
            _waitingForOperand = true;
            _justEvaluated = false;
        }

        string displayOp = OperatorChar(op);

        if (!_waitingForOperand && _currentInput != "")
        {
            _expression += _currentInput;
            _currentInput = "";
        }

        if (_expression.EndsWith("."))
            _expression += "0";

        if (_expression.Length > 0 && IsOperatorChar(_expression[^1]))
        {
            _expression = _expression[..^1] + displayOp;
        }
        else if (_expression.Length == 0)
        {
            _expression = "0" + displayOp;
        }
        else
        {
            _expression += displayOp;
        }

        _waitingForOperand = true;
        UpdateDisplay();
    }

    private void BtnEquals_Click(object? sender, EventArgs e)
    {
        if (_justEvaluated) return;

        string fullExpression = _expression + _currentInput;

        if (_expression.EndsWith("."))
            fullExpression = _expression + "0" + _currentInput;

        if (fullExpression.Length == 0)
            return;

        while (fullExpression.Length > 0 && IsOperatorChar(fullExpression[^1]))
            fullExpression = fullExpression[..^1];

        if (fullExpression.Length == 0) return;

        int openCount = fullExpression.Count(c => c == '(');
        int closeCount = fullExpression.Count(c => c == ')');
        for (int i = 0; i < openCount - closeCount; i++)
            fullExpression += ")";

        txtDisplay.Text = fullExpression + "=";

        string toEvaluate = fullExpression
            .Replace("×", "*")
            .Replace("÷", "/")
            .Replace("−", "-");

        double result;
        try
        {
            int pos = 0;
            result = ParseExpression(toEvaluate, ref pos);
        }
        catch
        {
            txtDisplay.Text = "错误";
            ResetAll();
            return;
        }

        string resultStr = FormatNumber(result);
        txtDisplay.Text = fullExpression + "=" + resultStr;

        _expression = fullExpression + "=" + resultStr;
        _currentInput = "";
        _waitingForOperand = true;
        _justEvaluated = true;
        _parenBalance = 0;
    }

    private double ParseExpression(string expr, ref int pos)
    {
        double left = ParseTerm(expr, ref pos);

        while (pos < expr.Length)
        {
            char op = expr[pos];
            if (op == '+')
            {
                pos++;
                double right = ParseTerm(expr, ref pos);
                left += right;
            }
            else if (op == '-')
            {
                pos++;
                double right = ParseTerm(expr, ref pos);
                left -= right;
            }
            else
            {
                break;
            }
        }
        return left;
    }

    private double ParseTerm(string expr, ref int pos)
    {
        double left = ParseFactor(expr, ref pos);

        while (pos < expr.Length)
        {
            char op = expr[pos];
            if (op == '*')
            {
                pos++;
                double right = ParseFactor(expr, ref pos);
                left *= right;
            }
            else if (op == '/')
            {
                pos++;
                double right = ParseFactor(expr, ref pos);
                if (right == 0) throw new DivideByZeroException();
                left /= right;
            }
            else
            {
                break;
            }
        }
        return left;
    }

    private double ParseFactor(string expr, ref int pos)
    {
        SkipSpaces(expr, ref pos);

        if (pos >= expr.Length)
            throw new FormatException();

        if (expr[pos] == '(')
        {
            pos++;
            double result = ParseExpression(expr, ref pos);
            if (pos < expr.Length && expr[pos] == ')')
                pos++;
            return result;
        }

        if (expr[pos] == '-' && (pos == 0 || expr[pos - 1] == '('
            || expr[pos - 1] == '+' || expr[pos - 1] == '-'
            || expr[pos - 1] == '*' || expr[pos - 1] == '/'))
        {
            pos++;
            return -ParseFactor(expr, ref pos);
        }

        return ParseNumber(expr, ref pos);
    }

    private double ParseNumber(string expr, ref int pos)
    {
        SkipSpaces(expr, ref pos);
        int start = pos;
        bool hasDecimal = false;

        while (pos < expr.Length)
        {
            char c = expr[pos];
            if (c >= '0' && c <= '9')
            {
                pos++;
            }
            else if (c == '.' && !hasDecimal)
            {
                hasDecimal = true;
                pos++;
            }
            else
            {
                break;
            }
        }

        if (start == pos)
            throw new FormatException();

        return double.Parse(expr[start..pos], System.Globalization.CultureInfo.InvariantCulture);
    }

    private void SkipSpaces(string expr, ref int pos)
    {
        while (pos < expr.Length && expr[pos] == ' ')
            pos++;
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        ResetAll();
        txtDisplay.Text = "0";
    }

    private void BtnNegate_Click(object? sender, EventArgs e)
    {
        if (_justEvaluated)
        {
            int eqIndex = _expression.LastIndexOf('=');
            if (eqIndex >= 0 && double.TryParse(_expression[(eqIndex + 1)..].Trim(), out double val))
            {
                val = -val;
                _expression = _expression[..(eqIndex + 1)] + FormatNumber(val);
                txtDisplay.Text = _expression;
            }
            return;
        }

        if (_waitingForOperand)
        {
            if (_expression.Length > 0 && IsOperatorChar(_expression[^1]))
            {
                _expression += "−";
                _waitingForOperand = false;
                UpdateDisplay();
            }
            return;
        }

        if (!string.IsNullOrEmpty(_currentInput) && _currentInput != "0")
        {
            if (_currentInput.StartsWith("-"))
                _currentInput = _currentInput[1..];
            else
                _currentInput = "-" + _currentInput;
            UpdateDisplay();
        }
    }

    private void BtnPercent_Click(object? sender, EventArgs e)
    {
        if (_justEvaluated)
        {
            int eqIndex = _expression.LastIndexOf('=');
            if (eqIndex >= 0 && double.TryParse(_expression[(eqIndex + 1)..].Trim(), out double val))
            {
                val /= 100.0;
                _expression = _expression[..(eqIndex + 1)] + FormatNumber(val);
                txtDisplay.Text = _expression;
            }
            return;
        }

        if (!_waitingForOperand && !string.IsNullOrEmpty(_currentInput))
        {
            if (double.TryParse(_currentInput, out double val))
            {
                val /= 100.0;
                _currentInput = FormatNumber(val);
                UpdateDisplay();
            }
        }
    }

    private void BtnBackspace_Click(object? sender, EventArgs e)
    {
        HandleBackspace();
    }

    private void HandleBackspace()
    {
        if (_justEvaluated) return;

        if (!_waitingForOperand)
        {
            if (!string.IsNullOrEmpty(_currentInput))
            {
                if (_currentInput.Length == 1 || (_currentInput.Length == 2 && _currentInput.StartsWith("-")))
                {
                    _currentInput = "";
                    _waitingForOperand = true;
                }
                else
                {
                    _currentInput = _currentInput[..^1];
                }
            }
            else if (_expression.Length > 0)
            {
                char last = _expression[^1];
                if (last == ')')
                {
                    _parenBalance++;
                    _expression = _expression[..^1];
                    _waitingForOperand = false;
                }
                else
                {
                    int end = _expression.Length - 1;
                    while (end >= 0 && (char.IsDigit(_expression[end]) || _expression[end] == '.'))
                        end--;
                    if (end >= 0 && end < _expression.Length - 1 && _expression[end] == '−' && CanBeUnaryNegation(end))
                        end--;

                    if (end < _expression.Length - 1)
                    {
                        _currentInput = _expression[(end + 1)..];
                        _expression = _expression[..(end + 1)];
                        _waitingForOperand = false;
                    }
                    else
                    {
                        _expression = _expression[..^1];
                        char newLast = _expression.Length > 0 ? _expression[^1] : '\0';
                        if (newLast == '(') _parenBalance = Math.Max(0, _parenBalance - 1);
                        _waitingForOperand = false;
                    }
                }
            }
        }
        else if (_expression.Length > 0)
        {
            char last = _expression[^1];
            if (last == '(') _parenBalance = Math.Max(0, _parenBalance - 1);
            if (last == ')') _parenBalance++;

            _expression = _expression[..^1];

            if (_expression.Length == 0)
            {
                _waitingForOperand = true;
            }
            else if (IsOperatorChar(_expression[^1]) || _expression[^1] == '(')
            {
                _waitingForOperand = true;
            }
            else
            {
                int end = _expression.Length - 1;
                while (end >= 0 && (char.IsDigit(_expression[end]) || _expression[end] == '.'))
                    end--;
                if (end >= 0 && end < _expression.Length - 1 && _expression[end] == '−' && CanBeUnaryNegation(end))
                    end--;

                if (end < _expression.Length - 1)
                {
                    _currentInput = _expression[(end + 1)..];
                    _expression = _expression[..(end + 1)];
                    _waitingForOperand = false;
                }
                else
                {
                    _waitingForOperand = false;
                }
            }
        }

        UpdateDisplay();
    }

    private bool CanBeUnaryNegation(int index)
    {
        if (index < 0) return false;
        if (index == 0) return true;
        char prev = _expression[index - 1];
        return prev == '(' || IsOperatorChar(prev);
    }

    private void UpdateDisplay()
    {
        if (string.IsNullOrEmpty(_expression) && string.IsNullOrEmpty(_currentInput))
        {
            txtDisplay.Text = "0";
        }
        else
        {
            txtDisplay.Text = _expression + _currentInput;
        }
    }

    private void ResetAll()
    {
        _expression = "";
        _currentInput = "";
        _waitingForOperand = true;
        _justEvaluated = false;
        _parenBalance = 0;
    }

    private static bool IsOperatorChar(char c)
    {
        return c == '+' || c == '−' || c == '×' || c == '÷';
    }

    private static string FormatNumber(double value)
    {
        if (double.IsInfinity(value) || double.IsNaN(value))
            return "错误";
        if (value == Math.Floor(value))
            return value.ToString("0.##########");
        return value.ToString("G15");
    }

    private static string OperatorChar(char op)
    {
        return op switch
        {
            '+' => "+",
            '-' => "−",
            '*' => "×",
            '/' => "÷",
            _ => ""
        };
    }
}
