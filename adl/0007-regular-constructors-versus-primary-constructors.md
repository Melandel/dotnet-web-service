```text
Current Status: Proposal - By: Minh-Tâm - Since: 2023-04-08
```

## 📋 Context and Problem Statement
> **How do we write object constructors?**

By using regular constructors everywhere:
* Fields can be defined at a uniform place in any class
* Fields can be readonly

## 💡 Considered Options
* **_Option 1: by using regular constructors everywhere_**
  * ✅ It is a widely used syntax in many languages
  * 🚫 Field declaration is redundant with constructor parameters
* _Option 2: by using primary constructors everywhere_
  * ✅ It is less verbose
  * 🚫🚫 It prevents making the fields readonly
* _Option 3: no rule, use both regular constructors & primary constructors_
  * ✅ No need to define a rule
  * 🚫 Source code is less uniform
