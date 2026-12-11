//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule primary-no-array-creation-expression
	//

	[DataContract]
	public class	primary_no_array_creation_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule primary-no-array-creation-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule primary-no-array-creation-expression
		{
			g_primary_no_array_creation_expression_1 = 1,	// literal

			g_primary_no_array_creation_expression_2 = 2,	// interpolated-string-expression

			g_primary_no_array_creation_expression_3 = 3,	// simple-name

			g_primary_no_array_creation_expression_4 = 4,	// parenthesized-expression

			g_primary_no_array_creation_expression_5 = 5,	// tuple-expression

			g_primary_no_array_creation_expression_6 = 6,	// member-access

			g_primary_no_array_creation_expression_7 = 7,	// null-conditional-member-access

			g_primary_no_array_creation_expression_8 = 8,	// invocation-expression

			g_primary_no_array_creation_expression_9 = 9,	// element-access

			g_primary_no_array_creation_expression_10 = 10,	// null-conditional-element-access

			g_primary_no_array_creation_expression_11 = 11,	// this-access

			g_primary_no_array_creation_expression_12 = 12,	// base-access

			g_primary_no_array_creation_expression_13 = 13,	// post-increment-expression

			g_primary_no_array_creation_expression_14 = 14,	// post-decrement-expression

			g_primary_no_array_creation_expression_15 = 15,	// object-creation-expression

			g_primary_no_array_creation_expression_16 = 16,	// delegate-creation-expression

			g_primary_no_array_creation_expression_17 = 17,	// anonymous-object-creation-expression

			g_primary_no_array_creation_expression_18 = 18,	// typeof-expression

			g_primary_no_array_creation_expression_19 = 19,	// sizeof-expression

			g_primary_no_array_creation_expression_20 = 20,	// checked-expression

			g_primary_no_array_creation_expression_21 = 21,	// unchecked-expression

			g_primary_no_array_creation_expression_22 = 22,	// default-value-expression

			g_primary_no_array_creation_expression_23 = 23,	// nameof-expression

			g_primary_no_array_creation_expression_24 = 24,	// anonymous-method-expression

			g_primary_no_array_creation_expression_25 = 25,	// pointer-member-access

			g_primary_no_array_creation_expression_26 = 26,	// pointer-element-access

			g_primary_no_array_creation_expression_27 = 27,	// stackalloc-expression

		};
		#endregion
		#region production markers associated with the syntax rule primary-no-array-creation-expression

		// markers associated with production: primary-no-array-creation-expression -> literal

		public enum production_marker_1 : ushort
		{
			m_literal,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> interpolated-string-expression

		public enum production_marker_2 : ushort
		{
			m_interpolated_string_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> simple-name

		public enum production_marker_3 : ushort
		{
			m_simple_name,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> parenthesized-expression

		public enum production_marker_4 : ushort
		{
			m_parenthesized_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> tuple-expression

		public enum production_marker_5 : ushort
		{
			m_tuple_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> member-access

		public enum production_marker_6 : ushort
		{
			m_member_access,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> null-conditional-member-access

		public enum production_marker_7 : ushort
		{
			m_null_conditional_member_access,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> invocation-expression

		public enum production_marker_8 : ushort
		{
			m_invocation_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> element-access

		public enum production_marker_9 : ushort
		{
			m_element_access,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> null-conditional-element-access

		public enum production_marker_10 : ushort
		{
			m_null_conditional_element_access,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> this-access

		public enum production_marker_11 : ushort
		{
			m_this_access,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> base-access

		public enum production_marker_12 : ushort
		{
			m_base_access,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> post-increment-expression

		public enum production_marker_13 : ushort
		{
			m_post_increment_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> post-decrement-expression

		public enum production_marker_14 : ushort
		{
			m_post_decrement_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> object-creation-expression

		public enum production_marker_15 : ushort
		{
			m_object_creation_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> delegate-creation-expression

		public enum production_marker_16 : ushort
		{
			m_delegate_creation_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> anonymous-object-creation-expression

		public enum production_marker_17 : ushort
		{
			m_anonymous_object_creation_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> typeof-expression

		public enum production_marker_18 : ushort
		{
			m_typeof_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> sizeof-expression

		public enum production_marker_19 : ushort
		{
			m_sizeof_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> checked-expression

		public enum production_marker_20 : ushort
		{
			m_checked_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> unchecked-expression

		public enum production_marker_21 : ushort
		{
			m_unchecked_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> default-value-expression

		public enum production_marker_22 : ushort
		{
			m_default_value_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> nameof-expression

		public enum production_marker_23 : ushort
		{
			m_nameof_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> anonymous-method-expression

		public enum production_marker_24 : ushort
		{
			m_anonymous_method_expression,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> pointer-member-access

		public enum production_marker_25 : ushort
		{
			m_pointer_member_access,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> pointer-element-access

		public enum production_marker_26 : ushort
		{
			m_pointer_element_access,
			final
		};

		// markers associated with production: primary-no-array-creation-expression -> stackalloc-expression

		public enum production_marker_27 : ushort
		{
			m_stackalloc_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule primary-no-array-creation-expression

		// Constructor declaration(s) associated with production(s) of syntax rule primary-no-array-creation-expression

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> literal

		//

		public primary_no_array_creation_expression (literal p_literal) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_literal = p_literal;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> interpolated-string-expression

		//

		public primary_no_array_creation_expression (interpolated_string_expression p_interpolated_string_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interpolated_string_expression = p_interpolated_string_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> simple-name

		//

		public primary_no_array_creation_expression (simple_name p_simple_name) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_simple_name = p_simple_name;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> parenthesized-expression

		//

		public primary_no_array_creation_expression (parenthesized_expression p_parenthesized_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_parenthesized_expression = p_parenthesized_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> tuple-expression

		//

		public primary_no_array_creation_expression (tuple_expression p_tuple_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_tuple_expression = p_tuple_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> member-access

		//

		public primary_no_array_creation_expression (member_access p_member_access) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_member_access = p_member_access;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> null-conditional-member-access

		//

		public primary_no_array_creation_expression (null_conditional_member_access p_null_conditional_member_access) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_null_conditional_member_access = p_null_conditional_member_access;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> invocation-expression

		//

		public primary_no_array_creation_expression (invocation_expression p_invocation_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_8)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_invocation_expression = p_invocation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> element-access

		//

		public primary_no_array_creation_expression (element_access p_element_access) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_9)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_element_access = p_element_access;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> null-conditional-element-access

		//

		public primary_no_array_creation_expression (null_conditional_element_access p_null_conditional_element_access) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_10)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_null_conditional_element_access = p_null_conditional_element_access;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> this-access

		//

		public primary_no_array_creation_expression (this_access p_this_access) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_11)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_this_access = p_this_access;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> base-access

		//

		public primary_no_array_creation_expression (base_access p_base_access) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_12)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_base_access = p_base_access;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> post-increment-expression

		//

		public primary_no_array_creation_expression (post_increment_expression p_post_increment_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_13)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_post_increment_expression = p_post_increment_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> post-decrement-expression

		//

		public primary_no_array_creation_expression (post_decrement_expression p_post_decrement_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_14)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_post_decrement_expression = p_post_decrement_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> object-creation-expression

		//

		public primary_no_array_creation_expression (object_creation_expression p_object_creation_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_15)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_object_creation_expression = p_object_creation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> delegate-creation-expression

		//

		public primary_no_array_creation_expression (delegate_creation_expression p_delegate_creation_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_16)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_delegate_creation_expression = p_delegate_creation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> anonymous-object-creation-expression

		//

		public primary_no_array_creation_expression (anonymous_object_creation_expression p_anonymous_object_creation_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_17)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_anonymous_object_creation_expression = p_anonymous_object_creation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> typeof-expression

		//

		public primary_no_array_creation_expression (typeof_expression p_typeof_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_18)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_typeof_expression = p_typeof_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> sizeof-expression

		//

		public primary_no_array_creation_expression (sizeof_expression p_sizeof_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_19)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_sizeof_expression = p_sizeof_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> checked-expression

		//

		public primary_no_array_creation_expression (checked_expression p_checked_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_20)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_checked_expression = p_checked_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> unchecked-expression

		//

		public primary_no_array_creation_expression (unchecked_expression p_unchecked_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_21)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unchecked_expression = p_unchecked_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> default-value-expression

		//

		public primary_no_array_creation_expression (default_value_expression p_default_value_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_22)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_default_value_expression = p_default_value_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> nameof-expression

		//

		public primary_no_array_creation_expression (nameof_expression p_nameof_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_23)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_nameof_expression = p_nameof_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> anonymous-method-expression

		//

		public primary_no_array_creation_expression (anonymous_method_expression p_anonymous_method_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_24)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_anonymous_method_expression = p_anonymous_method_expression;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> pointer-member-access

		//

		public primary_no_array_creation_expression (pointer_member_access p_pointer_member_access) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_25)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pointer_member_access = p_pointer_member_access;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> pointer-element-access

		//

		public primary_no_array_creation_expression (pointer_element_access p_pointer_element_access) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_26)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pointer_element_access = p_pointer_element_access;
		}

		//
		// Constructor associated with the following production(s)
		// primary-no-array-creation-expression -> stackalloc-expression

		//

		public primary_no_array_creation_expression (stackalloc_expression p_stackalloc_expression) : base ((uint) ProductionID._primary_no_array_creation_expression_ID, (uint) production_kind.g_primary_no_array_creation_expression_27)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_stackalloc_expression = p_stackalloc_expression;
		}

		public primary_no_array_creation_expression () { }

		// Copy constructor

		public primary_no_array_creation_expression (primary_no_array_creation_expression p_primary_no_array_creation_expression) : base (p_primary_no_array_creation_expression.id, p_primary_no_array_creation_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_primary_no_array_creation_expression.appInfo;
			switch ((production_kind) p_primary_no_array_creation_expression.kind)
			{
				case production_kind.g_primary_no_array_creation_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_literal = (p_primary_no_array_creation_expression.m_literal != null) ? new literal (p_primary_no_array_creation_expression.m_literal) : null) != null) m_literal.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interpolated_string_expression = (p_primary_no_array_creation_expression.m_interpolated_string_expression != null) ? new interpolated_string_expression (p_primary_no_array_creation_expression.m_interpolated_string_expression) : null) != null) m_interpolated_string_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_simple_name = (p_primary_no_array_creation_expression.m_simple_name != null) ? new simple_name (p_primary_no_array_creation_expression.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_parenthesized_expression = (p_primary_no_array_creation_expression.m_parenthesized_expression != null) ? new parenthesized_expression (p_primary_no_array_creation_expression.m_parenthesized_expression) : null) != null) m_parenthesized_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_tuple_expression = (p_primary_no_array_creation_expression.m_tuple_expression != null) ? new tuple_expression (p_primary_no_array_creation_expression.m_tuple_expression) : null) != null) m_tuple_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_member_access = (p_primary_no_array_creation_expression.m_member_access != null) ? new member_access (p_primary_no_array_creation_expression.m_member_access) : null) != null) m_member_access.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_null_conditional_member_access = (p_primary_no_array_creation_expression.m_null_conditional_member_access != null) ? new null_conditional_member_access (p_primary_no_array_creation_expression.m_null_conditional_member_access) : null) != null) m_null_conditional_member_access.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_invocation_expression = (p_primary_no_array_creation_expression.m_invocation_expression != null) ? new invocation_expression (p_primary_no_array_creation_expression.m_invocation_expression) : null) != null) m_invocation_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_element_access = (p_primary_no_array_creation_expression.m_element_access != null) ? new element_access (p_primary_no_array_creation_expression.m_element_access) : null) != null) m_element_access.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_10:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_null_conditional_element_access = (p_primary_no_array_creation_expression.m_null_conditional_element_access != null) ? new null_conditional_element_access (p_primary_no_array_creation_expression.m_null_conditional_element_access) : null) != null) m_null_conditional_element_access.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_11:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_this_access = (p_primary_no_array_creation_expression.m_this_access != null) ? new this_access (p_primary_no_array_creation_expression.m_this_access) : null) != null) m_this_access.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_12:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_base_access = (p_primary_no_array_creation_expression.m_base_access != null) ? new base_access (p_primary_no_array_creation_expression.m_base_access) : null) != null) m_base_access.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_13:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_post_increment_expression = (p_primary_no_array_creation_expression.m_post_increment_expression != null) ? new post_increment_expression (p_primary_no_array_creation_expression.m_post_increment_expression) : null) != null) m_post_increment_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_14:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_post_decrement_expression = (p_primary_no_array_creation_expression.m_post_decrement_expression != null) ? new post_decrement_expression (p_primary_no_array_creation_expression.m_post_decrement_expression) : null) != null) m_post_decrement_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_15:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_object_creation_expression = (p_primary_no_array_creation_expression.m_object_creation_expression != null) ? new object_creation_expression (p_primary_no_array_creation_expression.m_object_creation_expression) : null) != null) m_object_creation_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_16:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_delegate_creation_expression = (p_primary_no_array_creation_expression.m_delegate_creation_expression != null) ? new delegate_creation_expression (p_primary_no_array_creation_expression.m_delegate_creation_expression) : null) != null) m_delegate_creation_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_17:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_anonymous_object_creation_expression = (p_primary_no_array_creation_expression.m_anonymous_object_creation_expression != null) ? new anonymous_object_creation_expression (p_primary_no_array_creation_expression.m_anonymous_object_creation_expression) : null) != null) m_anonymous_object_creation_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_18:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_typeof_expression = (p_primary_no_array_creation_expression.m_typeof_expression != null) ? new typeof_expression (p_primary_no_array_creation_expression.m_typeof_expression) : null) != null) m_typeof_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_19:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_sizeof_expression = (p_primary_no_array_creation_expression.m_sizeof_expression != null) ? new sizeof_expression (p_primary_no_array_creation_expression.m_sizeof_expression) : null) != null) m_sizeof_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_20:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_checked_expression = (p_primary_no_array_creation_expression.m_checked_expression != null) ? new checked_expression (p_primary_no_array_creation_expression.m_checked_expression) : null) != null) m_checked_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_21:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unchecked_expression = (p_primary_no_array_creation_expression.m_unchecked_expression != null) ? new unchecked_expression (p_primary_no_array_creation_expression.m_unchecked_expression) : null) != null) m_unchecked_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_22:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_default_value_expression = (p_primary_no_array_creation_expression.m_default_value_expression != null) ? new default_value_expression (p_primary_no_array_creation_expression.m_default_value_expression) : null) != null) m_default_value_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_23:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_nameof_expression = (p_primary_no_array_creation_expression.m_nameof_expression != null) ? new nameof_expression (p_primary_no_array_creation_expression.m_nameof_expression) : null) != null) m_nameof_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_24:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_anonymous_method_expression = (p_primary_no_array_creation_expression.m_anonymous_method_expression != null) ? new anonymous_method_expression (p_primary_no_array_creation_expression.m_anonymous_method_expression) : null) != null) m_anonymous_method_expression.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_25:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pointer_member_access = (p_primary_no_array_creation_expression.m_pointer_member_access != null) ? new pointer_member_access (p_primary_no_array_creation_expression.m_pointer_member_access) : null) != null) m_pointer_member_access.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_26:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pointer_element_access = (p_primary_no_array_creation_expression.m_pointer_element_access != null) ? new pointer_element_access (p_primary_no_array_creation_expression.m_pointer_element_access) : null) != null) m_pointer_element_access.parent = this;
					break;
				case production_kind.g_primary_no_array_creation_expression_27:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_stackalloc_expression = (p_primary_no_array_creation_expression.m_stackalloc_expression != null) ? new stackalloc_expression (p_primary_no_array_creation_expression.m_stackalloc_expression) : null) != null) m_stackalloc_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "primary_no_array_creation_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new primary_no_array_creation_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_literal?.Dispose ();
			m_interpolated_string_expression?.Dispose ();
			m_simple_name?.Dispose ();
			m_parenthesized_expression?.Dispose ();
			m_tuple_expression?.Dispose ();
			m_member_access?.Dispose ();
			m_null_conditional_member_access?.Dispose ();
			m_invocation_expression?.Dispose ();
			m_element_access?.Dispose ();
			m_null_conditional_element_access?.Dispose ();
			m_this_access?.Dispose ();
			m_base_access?.Dispose ();
			m_post_increment_expression?.Dispose ();
			m_post_decrement_expression?.Dispose ();
			m_object_creation_expression?.Dispose ();
			m_delegate_creation_expression?.Dispose ();
			m_anonymous_object_creation_expression?.Dispose ();
			m_typeof_expression?.Dispose ();
			m_sizeof_expression?.Dispose ();
			m_checked_expression?.Dispose ();
			m_unchecked_expression?.Dispose ();
			m_default_value_expression?.Dispose ();
			m_nameof_expression?.Dispose ();
			m_anonymous_method_expression?.Dispose ();
			m_pointer_member_access?.Dispose ();
			m_pointer_element_access?.Dispose ();
			m_stackalloc_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule primary-no-array-creation-expression

		// Content changing function(s) associated with production(s) of syntax rule primary-no-array-creation-expression

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> literal

		//

		public void change(literal p_literal)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_literal = p_literal;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> interpolated-string-expression

		//

		public void change(interpolated_string_expression p_interpolated_string_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interpolated_string_expression = p_interpolated_string_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> simple-name

		//

		public void change(simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> parenthesized-expression

		//

		public void change(parenthesized_expression p_parenthesized_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_parenthesized_expression = p_parenthesized_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> tuple-expression

		//

		public void change(tuple_expression p_tuple_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_tuple_expression = p_tuple_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> member-access

		//

		public void change(member_access p_member_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_member_access = p_member_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> null-conditional-member-access

		//

		public void change(null_conditional_member_access p_null_conditional_member_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_null_conditional_member_access = p_null_conditional_member_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> invocation-expression

		//

		public void change(invocation_expression p_invocation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_8;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_invocation_expression = p_invocation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> element-access

		//

		public void change(element_access p_element_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_9;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_element_access = p_element_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> null-conditional-element-access

		//

		public void change(null_conditional_element_access p_null_conditional_element_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_10;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_null_conditional_element_access = p_null_conditional_element_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> this-access

		//

		public void change(this_access p_this_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_11;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_this_access = p_this_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> base-access

		//

		public void change(base_access p_base_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_12;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_base_access = p_base_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> post-increment-expression

		//

		public void change(post_increment_expression p_post_increment_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_13;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_post_increment_expression = p_post_increment_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> post-decrement-expression

		//

		public void change(post_decrement_expression p_post_decrement_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_14;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_post_decrement_expression = p_post_decrement_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> object-creation-expression

		//

		public void change(object_creation_expression p_object_creation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_15;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_object_creation_expression = p_object_creation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> delegate-creation-expression

		//

		public void change(delegate_creation_expression p_delegate_creation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_16;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_delegate_creation_expression = p_delegate_creation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> anonymous-object-creation-expression

		//

		public void change(anonymous_object_creation_expression p_anonymous_object_creation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_17;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_anonymous_object_creation_expression = p_anonymous_object_creation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> typeof-expression

		//

		public void change(typeof_expression p_typeof_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_18;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_typeof_expression = p_typeof_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> sizeof-expression

		//

		public void change(sizeof_expression p_sizeof_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_19;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_sizeof_expression = p_sizeof_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> checked-expression

		//

		public void change(checked_expression p_checked_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_20;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_checked_expression = p_checked_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> unchecked-expression

		//

		public void change(unchecked_expression p_unchecked_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_21;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unchecked_expression = p_unchecked_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> default-value-expression

		//

		public void change(default_value_expression p_default_value_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_22;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_default_value_expression = p_default_value_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> nameof-expression

		//

		public void change(nameof_expression p_nameof_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_23;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_nameof_expression = p_nameof_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> anonymous-method-expression

		//

		public void change(anonymous_method_expression p_anonymous_method_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_24;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_anonymous_method_expression = p_anonymous_method_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> pointer-member-access

		//

		public void change(pointer_member_access p_pointer_member_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_25;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pointer_member_access = p_pointer_member_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> pointer-element-access

		//

		public void change(pointer_element_access p_pointer_element_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_26;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pointer_element_access = p_pointer_element_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// primary-no-array-creation-expression -> stackalloc-expression

		//

		public void change(stackalloc_expression p_stackalloc_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_primary_no_array_creation_expression_27;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_stackalloc_expression = p_stackalloc_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule primary-no-array-creation-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_literal != null) && m_literal.checkInclusion (element) ||
				(m_interpolated_string_expression != null) && m_interpolated_string_expression.checkInclusion (element) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				(m_parenthesized_expression != null) && m_parenthesized_expression.checkInclusion (element) ||
				(m_tuple_expression != null) && m_tuple_expression.checkInclusion (element) ||
				(m_member_access != null) && m_member_access.checkInclusion (element) ||
				(m_null_conditional_member_access != null) && m_null_conditional_member_access.checkInclusion (element) ||
				(m_invocation_expression != null) && m_invocation_expression.checkInclusion (element) ||
				(m_element_access != null) && m_element_access.checkInclusion (element) ||
				(m_null_conditional_element_access != null) && m_null_conditional_element_access.checkInclusion (element) ||
				(m_this_access != null) && m_this_access.checkInclusion (element) ||
				(m_base_access != null) && m_base_access.checkInclusion (element) ||
				(m_post_increment_expression != null) && m_post_increment_expression.checkInclusion (element) ||
				(m_post_decrement_expression != null) && m_post_decrement_expression.checkInclusion (element) ||
				(m_object_creation_expression != null) && m_object_creation_expression.checkInclusion (element) ||
				(m_delegate_creation_expression != null) && m_delegate_creation_expression.checkInclusion (element) ||
				(m_anonymous_object_creation_expression != null) && m_anonymous_object_creation_expression.checkInclusion (element) ||
				(m_typeof_expression != null) && m_typeof_expression.checkInclusion (element) ||
				(m_sizeof_expression != null) && m_sizeof_expression.checkInclusion (element) ||
				(m_checked_expression != null) && m_checked_expression.checkInclusion (element) ||
				(m_unchecked_expression != null) && m_unchecked_expression.checkInclusion (element) ||
				(m_default_value_expression != null) && m_default_value_expression.checkInclusion (element) ||
				(m_nameof_expression != null) && m_nameof_expression.checkInclusion (element) ||
				(m_anonymous_method_expression != null) && m_anonymous_method_expression.checkInclusion (element) ||
				(m_pointer_member_access != null) && m_pointer_member_access.checkInclusion (element) ||
				(m_pointer_element_access != null) && m_pointer_element_access.checkInclusion (element) ||
				(m_stackalloc_expression != null) && m_stackalloc_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule primary-no-array-creation-expression

		//
		// emit production tree node associated with any production of syntax rule primary-no-array-creation-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_primary_no_array_creation_expression_1:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: literal

					s += m_literal.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_2:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: interpolated-string-expression

					s += m_interpolated_string_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_3:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: simple-name

					s += m_simple_name.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_4:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: parenthesized-expression

					s += m_parenthesized_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_5:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: tuple-expression

					s += m_tuple_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_6:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: member-access

					s += m_member_access.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_7:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-member-access

					s += m_null_conditional_member_access.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_8:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: invocation-expression

					s += m_invocation_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_9:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: element-access

					s += m_element_access.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_10:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-element-access

					s += m_null_conditional_element_access.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_11:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: this-access

					s += m_this_access.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_12:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: base-access

					s += m_base_access.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_13:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: post-increment-expression

					s += m_post_increment_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_14:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: post-decrement-expression

					s += m_post_decrement_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_15:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: object-creation-expression

					s += m_object_creation_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_16:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: delegate-creation-expression

					s += m_delegate_creation_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_17:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-object-creation-expression

					s += m_anonymous_object_creation_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_18:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: typeof-expression

					s += m_typeof_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_19:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: sizeof-expression

					s += m_sizeof_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_20:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: checked-expression

					s += m_checked_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_21:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: unchecked-expression

					s += m_unchecked_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_22:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: default-value-expression

					s += m_default_value_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_23:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: nameof-expression

					s += m_nameof_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_24:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-method-expression

					s += m_anonymous_method_expression.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_25:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-member-access

					s += m_pointer_member_access.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_26:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-element-access

					s += m_pointer_element_access.Emit (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_27:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: stackalloc-expression

					s += m_stackalloc_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule primary-no-array-creation-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "primary_no_array_creation_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_primary_no_array_creation_expression_1:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: literal

					s += m_literal.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_2:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: interpolated-string-expression

					s += m_interpolated_string_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_3:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: simple-name

					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_4:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: parenthesized-expression

					s += m_parenthesized_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_5:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: tuple-expression

					s += m_tuple_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_6:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: member-access

					s += m_member_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_7:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-member-access

					s += m_null_conditional_member_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_8:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: invocation-expression

					s += m_invocation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_9:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: element-access

					s += m_element_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_10:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-element-access

					s += m_null_conditional_element_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_11:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: this-access

					s += m_this_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_12:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: base-access

					s += m_base_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_13:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: post-increment-expression

					s += m_post_increment_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_14:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: post-decrement-expression

					s += m_post_decrement_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_15:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: object-creation-expression

					s += m_object_creation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_16:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: delegate-creation-expression

					s += m_delegate_creation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_17:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-object-creation-expression

					s += m_anonymous_object_creation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_18:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: typeof-expression

					s += m_typeof_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_19:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: sizeof-expression

					s += m_sizeof_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_20:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: checked-expression

					s += m_checked_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_21:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: unchecked-expression

					s += m_unchecked_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_22:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: default-value-expression

					s += m_default_value_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_23:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: nameof-expression

					s += m_nameof_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_24:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-method-expression

					s += m_anonymous_method_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_25:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-member-access

					s += m_pointer_member_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_26:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-element-access

					s += m_pointer_element_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_primary_no_array_creation_expression_27:
					// emit syntax tree node associated with production
					// primary-no-array-creation-expression: stackalloc-expression

					s += m_stackalloc_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule primary-no-array-creation-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule primary-no-array-creation-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			primary_no_array_creation_expression.production_kind kind = (primary_no_array_creation_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_1:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: literal

						m_literal.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_2:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: interpolated-string-expression

						m_interpolated_string_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_3:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: simple-name

						m_simple_name.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_4:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: parenthesized-expression

						m_parenthesized_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_5:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: tuple-expression

						m_tuple_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_6:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: member-access

						m_member_access.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_7:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-member-access

						m_null_conditional_member_access.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_8:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: invocation-expression

						m_invocation_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_9:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: element-access

						m_element_access.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_10:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-element-access

						m_null_conditional_element_access.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_11:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: this-access

						m_this_access.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_12:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: base-access

						m_base_access.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_13:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: post-increment-expression

						m_post_increment_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_14:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: post-decrement-expression

						m_post_decrement_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_15:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: object-creation-expression

						m_object_creation_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_16:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: delegate-creation-expression

						m_delegate_creation_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_17:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-object-creation-expression

						m_anonymous_object_creation_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_18:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: typeof-expression

						m_typeof_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_19:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: sizeof-expression

						m_sizeof_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_20:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: checked-expression

						m_checked_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_21:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: unchecked-expression

						m_unchecked_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_22:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: default-value-expression

						m_default_value_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_23:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: nameof-expression

						m_nameof_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_24:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-method-expression

						m_anonymous_method_expression.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_25:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-member-access

						m_pointer_member_access.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_26:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-element-access

						m_pointer_element_access.Visit (visitor, appData);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_27:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: stackalloc-expression

						m_stackalloc_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_literal?.reparent (this);
			m_interpolated_string_expression?.reparent (this);
			m_simple_name?.reparent (this);
			m_parenthesized_expression?.reparent (this);
			m_tuple_expression?.reparent (this);
			m_member_access?.reparent (this);
			m_null_conditional_member_access?.reparent (this);
			m_invocation_expression?.reparent (this);
			m_element_access?.reparent (this);
			m_null_conditional_element_access?.reparent (this);
			m_this_access?.reparent (this);
			m_base_access?.reparent (this);
			m_post_increment_expression?.reparent (this);
			m_post_decrement_expression?.reparent (this);
			m_object_creation_expression?.reparent (this);
			m_delegate_creation_expression?.reparent (this);
			m_anonymous_object_creation_expression?.reparent (this);
			m_typeof_expression?.reparent (this);
			m_sizeof_expression?.reparent (this);
			m_checked_expression?.reparent (this);
			m_unchecked_expression?.reparent (this);
			m_default_value_expression?.reparent (this);
			m_nameof_expression?.reparent (this);
			m_anonymous_method_expression?.reparent (this);
			m_pointer_member_access?.reparent (this);
			m_pointer_element_access?.reparent (this);
			m_stackalloc_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule primary-no-array-creation-expression
		//

		public void _init ()
		{
			m_literal = null;
			m_interpolated_string_expression = null;
			m_simple_name = null;
			m_parenthesized_expression = null;
			m_tuple_expression = null;
			m_member_access = null;
			m_null_conditional_member_access = null;
			m_invocation_expression = null;
			m_element_access = null;
			m_null_conditional_element_access = null;
			m_this_access = null;
			m_base_access = null;
			m_post_increment_expression = null;
			m_post_decrement_expression = null;
			m_object_creation_expression = null;
			m_delegate_creation_expression = null;
			m_anonymous_object_creation_expression = null;
			m_typeof_expression = null;
			m_sizeof_expression = null;
			m_checked_expression = null;
			m_unchecked_expression = null;
			m_default_value_expression = null;
			m_nameof_expression = null;
			m_anonymous_method_expression = null;
			m_pointer_member_access = null;
			m_pointer_element_access = null;
			m_stackalloc_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule primary-no-array-creation-expression

		// counter of all nodes associated with syntax rule primary-no-array-creation-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule primary-no-array-creation-expression
		[DataMember (Name = "m_literal")] public literal m_literal { get; private set; }
		[DataMember (Name = "m_interpolated_string_expression")] public interpolated_string_expression m_interpolated_string_expression { get; private set; }
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		[DataMember (Name = "m_parenthesized_expression")] public parenthesized_expression m_parenthesized_expression { get; private set; }
		[DataMember (Name = "m_tuple_expression")] public tuple_expression m_tuple_expression { get; private set; }
		[DataMember (Name = "m_member_access")] public member_access m_member_access { get; private set; }
		[DataMember (Name = "m_null_conditional_member_access")] public null_conditional_member_access m_null_conditional_member_access { get; private set; }
		[DataMember (Name = "m_invocation_expression")] public invocation_expression m_invocation_expression { get; private set; }
		[DataMember (Name = "m_element_access")] public element_access m_element_access { get; private set; }
		[DataMember (Name = "m_null_conditional_element_access")] public null_conditional_element_access m_null_conditional_element_access { get; private set; }
		[DataMember (Name = "m_this_access")] public this_access m_this_access { get; private set; }
		[DataMember (Name = "m_base_access")] public base_access m_base_access { get; private set; }
		[DataMember (Name = "m_post_increment_expression")] public post_increment_expression m_post_increment_expression { get; private set; }
		[DataMember (Name = "m_post_decrement_expression")] public post_decrement_expression m_post_decrement_expression { get; private set; }
		[DataMember (Name = "m_object_creation_expression")] public object_creation_expression m_object_creation_expression { get; private set; }
		[DataMember (Name = "m_delegate_creation_expression")] public delegate_creation_expression m_delegate_creation_expression { get; private set; }
		[DataMember (Name = "m_anonymous_object_creation_expression")] public anonymous_object_creation_expression m_anonymous_object_creation_expression { get; private set; }
		[DataMember (Name = "m_typeof_expression")] public typeof_expression m_typeof_expression { get; private set; }
		[DataMember (Name = "m_sizeof_expression")] public sizeof_expression m_sizeof_expression { get; private set; }
		[DataMember (Name = "m_checked_expression")] public checked_expression m_checked_expression { get; private set; }
		[DataMember (Name = "m_unchecked_expression")] public unchecked_expression m_unchecked_expression { get; private set; }
		[DataMember (Name = "m_default_value_expression")] public default_value_expression m_default_value_expression { get; private set; }
		[DataMember (Name = "m_nameof_expression")] public nameof_expression m_nameof_expression { get; private set; }
		[DataMember (Name = "m_anonymous_method_expression")] public anonymous_method_expression m_anonymous_method_expression { get; private set; }
		[DataMember (Name = "m_pointer_member_access")] public pointer_member_access m_pointer_member_access { get; private set; }
		[DataMember (Name = "m_pointer_element_access")] public pointer_element_access m_pointer_element_access { get; private set; }
		[DataMember (Name = "m_stackalloc_expression")] public stackalloc_expression m_stackalloc_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule primary-no-array-creation-expression

		// delegate function (callback) prototype associated with syntax rule primary-no-array-creation-expression
		public delegate bool primary_no_array_creation_expression_Callback (SyntaxTreeCallbackReason reason, primary_no_array_creation_expression.production_kind kind, primary_no_array_creation_expression p_primary_no_array_creation_expression);

		// event associated with syntax rule primary-no-array-creation-expression
		public event primary_no_array_creation_expression_Callback primary_no_array_creation_expression_Event;

		// event trigger associated with syntax rule primary-no-array-creation-expression
		public bool Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason reason, primary_no_array_creation_expression.production_kind kind, primary_no_array_creation_expression p_primary_no_array_creation_expression)
		{
			bool? status = primary_no_array_creation_expression_Event?.Invoke (reason, kind, p_primary_no_array_creation_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule primary-no-array-creation-expression
		//
		// traverse syntax tree node associated with any production of syntax rule primary-no-array-creation-expression
		//

		public void Traverse (primary_no_array_creation_expression p_primary_no_array_creation_expression)
		{
			if (p_primary_no_array_creation_expression.isLocked())
				return;
			p_primary_no_array_creation_expression.dolock();
			primary_no_array_creation_expression.production_kind kind = (primary_no_array_creation_expression.production_kind) p_primary_no_array_creation_expression.kind;
			p_primary_no_array_creation_expression.turn_reset ();
			if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_primary_no_array_creation_expression))
			switch (kind)
			{
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_1:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: literal

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_literal);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_2:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: interpolated-string-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_interpolated_string_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_3:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: simple-name

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_simple_name);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_4:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: parenthesized-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_parenthesized_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_5:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: tuple-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_tuple_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_6:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: member-access

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_member_access);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_7:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-member-access

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_null_conditional_member_access);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_8:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: invocation-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_invocation_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_9:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: element-access

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_element_access);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_10:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-element-access

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_null_conditional_element_access);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_11:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: this-access

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_this_access);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_12:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: base-access

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_base_access);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_13:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: post-increment-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_post_increment_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_14:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: post-decrement-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_post_decrement_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_15:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: object-creation-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_object_creation_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_16:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: delegate-creation-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_delegate_creation_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_17:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-object-creation-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_anonymous_object_creation_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_18:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: typeof-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_typeof_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_19:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: sizeof-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_sizeof_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_20:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: checked-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_checked_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_21:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: unchecked-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_unchecked_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_22:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: default-value-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_default_value_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_23:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: nameof-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_nameof_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_24:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-method-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_anonymous_method_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_25:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-member-access

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_pointer_member_access);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_26:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-element-access

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_pointer_element_access);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_27:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: stackalloc-expression

					if (Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression))
						Traverse (p_primary_no_array_creation_expression.m_stackalloc_expression);
					p_primary_no_array_creation_expression.turn_inc ();
					Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_primary_no_array_creation_expression);
				break;
			}
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_primary_no_array_creation_expression);
			p_primary_no_array_creation_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule primary-no-array-creation-expression
		//

		public void TraverseCommon (primary_no_array_creation_expression p_primary_no_array_creation_expression)
		{
			primary_no_array_creation_expression.production_kind kind = (primary_no_array_creation_expression.production_kind) p_primary_no_array_creation_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_primary_no_array_creation_expression))
			switch (kind)
			{
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_1:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: literal

						TraverseCommon (p_primary_no_array_creation_expression.m_literal);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_2:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: interpolated-string-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_interpolated_string_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_3:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: simple-name

						TraverseCommon (p_primary_no_array_creation_expression.m_simple_name);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_4:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: parenthesized-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_parenthesized_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_5:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: tuple-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_tuple_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_6:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: member-access

						TraverseCommon (p_primary_no_array_creation_expression.m_member_access);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_7:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-member-access

						TraverseCommon (p_primary_no_array_creation_expression.m_null_conditional_member_access);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_8:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: invocation-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_invocation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_9:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: element-access

						TraverseCommon (p_primary_no_array_creation_expression.m_element_access);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_10:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: null-conditional-element-access

						TraverseCommon (p_primary_no_array_creation_expression.m_null_conditional_element_access);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_11:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: this-access

						TraverseCommon (p_primary_no_array_creation_expression.m_this_access);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_12:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: base-access

						TraverseCommon (p_primary_no_array_creation_expression.m_base_access);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_13:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: post-increment-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_post_increment_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_14:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: post-decrement-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_post_decrement_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_15:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: object-creation-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_object_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_16:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: delegate-creation-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_delegate_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_17:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-object-creation-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_anonymous_object_creation_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_18:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: typeof-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_typeof_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_19:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: sizeof-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_sizeof_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_20:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: checked-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_checked_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_21:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: unchecked-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_unchecked_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_22:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: default-value-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_default_value_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_23:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: nameof-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_nameof_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_24:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: anonymous-method-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_anonymous_method_expression);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_25:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-member-access

						TraverseCommon (p_primary_no_array_creation_expression.m_pointer_member_access);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_26:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: pointer-element-access

						TraverseCommon (p_primary_no_array_creation_expression.m_pointer_element_access);
				break;
				case primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_27:
					// traverse syntax tree node associated with production
					// primary-no-array-creation-expression: stackalloc-expression

						TraverseCommon (p_primary_no_array_creation_expression.m_stackalloc_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_primary_no_array_creation_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule primary-no-array-creation-expression

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: literal

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_1 (literal p_literal)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_literal);
			p_literal.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_1, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: interpolated-string-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_2 (interpolated_string_expression p_interpolated_string_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_interpolated_string_expression);
			p_interpolated_string_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_2, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: simple-name

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_3 (simple_name p_simple_name)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_simple_name);
			p_simple_name.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_3, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: parenthesized-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_4 (parenthesized_expression p_parenthesized_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_parenthesized_expression);
			p_parenthesized_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_4, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: tuple-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_5 (tuple_expression p_tuple_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_tuple_expression);
			p_tuple_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_5, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: member-access

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_6 (member_access p_member_access)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_member_access);
			p_member_access.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_6, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: null-conditional-member-access

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_7 (null_conditional_member_access p_null_conditional_member_access)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_null_conditional_member_access);
			p_null_conditional_member_access.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_7, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: invocation-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_8 (invocation_expression p_invocation_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_invocation_expression);
			p_invocation_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_8, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: element-access

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_9 (element_access p_element_access)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_element_access);
			p_element_access.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_9, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: null-conditional-element-access

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_10 (null_conditional_element_access p_null_conditional_element_access)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_null_conditional_element_access);
			p_null_conditional_element_access.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_10, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: this-access

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_11 (this_access p_this_access)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_this_access);
			p_this_access.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_11, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: base-access

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_12 (base_access p_base_access)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_base_access);
			p_base_access.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_12, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: post-increment-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_13 (post_increment_expression p_post_increment_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_post_increment_expression);
			p_post_increment_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_13, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: post-decrement-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_14 (post_decrement_expression p_post_decrement_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_post_decrement_expression);
			p_post_decrement_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_14, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: object-creation-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_15 (object_creation_expression p_object_creation_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_object_creation_expression);
			p_object_creation_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_15, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: delegate-creation-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_16 (delegate_creation_expression p_delegate_creation_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_delegate_creation_expression);
			p_delegate_creation_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_16, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: anonymous-object-creation-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_17 (anonymous_object_creation_expression p_anonymous_object_creation_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_anonymous_object_creation_expression);
			p_anonymous_object_creation_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_17, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: typeof-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_18 (typeof_expression p_typeof_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_typeof_expression);
			p_typeof_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_18, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: sizeof-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_19 (sizeof_expression p_sizeof_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_sizeof_expression);
			p_sizeof_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_19, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: checked-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_20 (checked_expression p_checked_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_checked_expression);
			p_checked_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_20, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: unchecked-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_21 (unchecked_expression p_unchecked_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_unchecked_expression);
			p_unchecked_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_21, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: default-value-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_22 (default_value_expression p_default_value_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_default_value_expression);
			p_default_value_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_22, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: nameof-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_23 (nameof_expression p_nameof_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_nameof_expression);
			p_nameof_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_23, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: anonymous-method-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_24 (anonymous_method_expression p_anonymous_method_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_anonymous_method_expression);
			p_anonymous_method_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_24, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: pointer-member-access

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_25 (pointer_member_access p_pointer_member_access)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_pointer_member_access);
			p_pointer_member_access.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_25, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: pointer-element-access

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_26 (pointer_element_access p_pointer_element_access)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_pointer_element_access);
			p_pointer_element_access.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_26, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// primary-no-array-creation-expression: stackalloc-expression

		//

		public primary_no_array_creation_expression primary_no_array_creation_expression_27 (stackalloc_expression p_stackalloc_expression)
		{
			primary_no_array_creation_expression p_primary_no_array_creation_expression_ref = new primary_no_array_creation_expression(p_stackalloc_expression);
			p_stackalloc_expression.parent = p_primary_no_array_creation_expression_ref;
			Raise_primary_no_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, primary_no_array_creation_expression.production_kind.g_primary_no_array_creation_expression_27, p_primary_no_array_creation_expression_ref);
			return p_primary_no_array_creation_expression_ref;
		}
		#endregion
	};
}
