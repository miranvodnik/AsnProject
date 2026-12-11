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
	// class associated with syntax rule overloadable-binary-operator
	//

	[DataContract]
	public class	overloadable_binary_operator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule overloadable-binary-operator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule overloadable-binary-operator
		{
			g_overloadable_binary_operator_1 = 1,	// '+'

			g_overloadable_binary_operator_2 = 2,	// '-'

			g_overloadable_binary_operator_3 = 3,	// '*'

			g_overloadable_binary_operator_4 = 4,	// '/'

			g_overloadable_binary_operator_5 = 5,	// '%'

			g_overloadable_binary_operator_6 = 6,	// '&'

			g_overloadable_binary_operator_7 = 7,	// '|'

			g_overloadable_binary_operator_8 = 8,	// '^'

			g_overloadable_binary_operator_9 = 9,	// '<<'

			g_overloadable_binary_operator_10 = 10,	// right-shift

			g_overloadable_binary_operator_11 = 11,	// '=='

			g_overloadable_binary_operator_12 = 12,	// '!='

			g_overloadable_binary_operator_13 = 13,	// '>'

			g_overloadable_binary_operator_14 = 14,	// '<'

			g_overloadable_binary_operator_15 = 15,	// '>='

			g_overloadable_binary_operator_16 = 16,	// '<='

		};
		#endregion
		#region production markers associated with the syntax rule overloadable-binary-operator

		// markers associated with production: overloadable-binary-operator -> '+'

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '-'

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '*'

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '/'

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '%'

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '&'

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '|'

		public enum production_marker_7 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '^'

		public enum production_marker_8 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '<<'

		public enum production_marker_9 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> right-shift

		public enum production_marker_10 : ushort
		{
			m_right_shift,
			final
		};

		// markers associated with production: overloadable-binary-operator -> '=='

		public enum production_marker_11 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '!='

		public enum production_marker_12 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '>'

		public enum production_marker_13 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '<'

		public enum production_marker_14 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '>='

		public enum production_marker_15 : ushort
		{
			final
		};

		// markers associated with production: overloadable-binary-operator -> '<='

		public enum production_marker_16 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule overloadable-binary-operator

		// Constructor declaration(s) associated with production(s) of syntax rule overloadable-binary-operator

		//
		// Constructor associated with the following production(s)
		// overloadable-binary-operator -> '+'

		// overloadable-binary-operator -> '-'

		// overloadable-binary-operator -> '*'

		// overloadable-binary-operator -> '/'

		// overloadable-binary-operator -> '%'

		// overloadable-binary-operator -> '&'

		// overloadable-binary-operator -> '|'

		// overloadable-binary-operator -> '^'

		// overloadable-binary-operator -> '<<'

		// overloadable-binary-operator -> '=='

		// overloadable-binary-operator -> '!='

		// overloadable-binary-operator -> '>'

		// overloadable-binary-operator -> '<'

		// overloadable-binary-operator -> '>='

		// overloadable-binary-operator -> '<='

		//

		public overloadable_binary_operator (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._overloadable_binary_operator_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_overloadable_binary_operator_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_add_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_sub_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_mul_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_div_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_mod_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_and_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_or_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_xor_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_lsh_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_11:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_eq_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_12:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_neq_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_13:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_gt_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_14:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_lt_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_15:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_gteq_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_16:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_lteq_op = p_token;
				break;
			default:
				{
					string[] args = new string[] { "overloadable_binary_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// overloadable-binary-operator -> right-shift

		//

		public overloadable_binary_operator (right_shift p_right_shift) : base ((uint) ProductionID._overloadable_binary_operator_ID, (uint) production_kind.g_overloadable_binary_operator_10)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_right_shift = p_right_shift;
		}

		public overloadable_binary_operator () { }

		// Copy constructor

		public overloadable_binary_operator (overloadable_binary_operator p_overloadable_binary_operator) : base (p_overloadable_binary_operator.id, p_overloadable_binary_operator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_overloadable_binary_operator.appInfo;
			switch ((production_kind) p_overloadable_binary_operator.kind)
			{
				case production_kind.g_overloadable_binary_operator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_add_op = (p_overloadable_binary_operator.m_add_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_add_op) : null) != null) m_add_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_sub_op = (p_overloadable_binary_operator.m_sub_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_sub_op) : null) != null) m_sub_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_mul_op = (p_overloadable_binary_operator.m_mul_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_mul_op) : null) != null) m_mul_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_div_op = (p_overloadable_binary_operator.m_div_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_div_op) : null) != null) m_div_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_mod_op = (p_overloadable_binary_operator.m_mod_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_mod_op) : null) != null) m_mod_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_and_op = (p_overloadable_binary_operator.m_and_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_and_op) : null) != null) m_and_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_or_op = (p_overloadable_binary_operator.m_or_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_or_op) : null) != null) m_or_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_xor_op = (p_overloadable_binary_operator.m_xor_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_xor_op) : null) != null) m_xor_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_lsh_op = (p_overloadable_binary_operator.m_lsh_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_lsh_op) : null) != null) m_lsh_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_11:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_eq_op = (p_overloadable_binary_operator.m_eq_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_eq_op) : null) != null) m_eq_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_12:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_neq_op = (p_overloadable_binary_operator.m_neq_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_neq_op) : null) != null) m_neq_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_13:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_gt_op = (p_overloadable_binary_operator.m_gt_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_gt_op) : null) != null) m_gt_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_14:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_lt_op = (p_overloadable_binary_operator.m_lt_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_lt_op) : null) != null) m_lt_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_15:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_gteq_op = (p_overloadable_binary_operator.m_gteq_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_gteq_op) : null) != null) m_gteq_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_16:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_lteq_op = (p_overloadable_binary_operator.m_lteq_op != null) ? new SyntaxTreeToken (p_overloadable_binary_operator.m_lteq_op) : null) != null) m_lteq_op.parent = this;
					break;
				case production_kind.g_overloadable_binary_operator_10:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_right_shift = (p_overloadable_binary_operator.m_right_shift != null) ? new right_shift (p_overloadable_binary_operator.m_right_shift) : null) != null) m_right_shift.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "overloadable_binary_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new overloadable_binary_operator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_add_op?.Dispose ();
			m_sub_op?.Dispose ();
			m_mul_op?.Dispose ();
			m_div_op?.Dispose ();
			m_mod_op?.Dispose ();
			m_and_op?.Dispose ();
			m_or_op?.Dispose ();
			m_xor_op?.Dispose ();
			m_lsh_op?.Dispose ();
			m_right_shift?.Dispose ();
			m_eq_op?.Dispose ();
			m_neq_op?.Dispose ();
			m_gt_op?.Dispose ();
			m_lt_op?.Dispose ();
			m_gteq_op?.Dispose ();
			m_lteq_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule overloadable-binary-operator

		// Content changing function(s) associated with production(s) of syntax rule overloadable-binary-operator

		//
		// Content changing function associated with following production(s)
		// overloadable-binary-operator -> '+'

		// overloadable-binary-operator -> '-'

		// overloadable-binary-operator -> '*'

		// overloadable-binary-operator -> '/'

		// overloadable-binary-operator -> '%'

		// overloadable-binary-operator -> '&'

		// overloadable-binary-operator -> '|'

		// overloadable-binary-operator -> '^'

		// overloadable-binary-operator -> '<<'

		// overloadable-binary-operator -> '=='

		// overloadable-binary-operator -> '!='

		// overloadable-binary-operator -> '>'

		// overloadable-binary-operator -> '<'

		// overloadable-binary-operator -> '>='

		// overloadable-binary-operator -> '<='

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_overloadable_binary_operator_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_add_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_sub_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_mul_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_div_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_mod_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_and_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_or_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_xor_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_lsh_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_11:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_eq_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_12:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_neq_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_13:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_gt_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_14:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_lt_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_15:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_gteq_op = p_token;
				break;
			case production_kind.g_overloadable_binary_operator_16:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_lteq_op = p_token;
				break;
			default:
				{
					string[] args = new string[] { "overloadable_binary_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// overloadable-binary-operator -> right-shift

		//

		public void change(right_shift p_right_shift)
		{
			_init ();
			this.kind = (uint) production_kind.g_overloadable_binary_operator_10;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_right_shift = p_right_shift;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule overloadable-binary-operator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_add_op != null) && m_add_op.checkInclusion (element) ||
				(m_sub_op != null) && m_sub_op.checkInclusion (element) ||
				(m_mul_op != null) && m_mul_op.checkInclusion (element) ||
				(m_div_op != null) && m_div_op.checkInclusion (element) ||
				(m_mod_op != null) && m_mod_op.checkInclusion (element) ||
				(m_and_op != null) && m_and_op.checkInclusion (element) ||
				(m_or_op != null) && m_or_op.checkInclusion (element) ||
				(m_xor_op != null) && m_xor_op.checkInclusion (element) ||
				(m_lsh_op != null) && m_lsh_op.checkInclusion (element) ||
				(m_right_shift != null) && m_right_shift.checkInclusion (element) ||
				(m_eq_op != null) && m_eq_op.checkInclusion (element) ||
				(m_neq_op != null) && m_neq_op.checkInclusion (element) ||
				(m_gt_op != null) && m_gt_op.checkInclusion (element) ||
				(m_lt_op != null) && m_lt_op.checkInclusion (element) ||
				(m_gteq_op != null) && m_gteq_op.checkInclusion (element) ||
				(m_lteq_op != null) && m_lteq_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule overloadable-binary-operator

		//
		// emit production tree node associated with any production of syntax rule overloadable-binary-operator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_overloadable_binary_operator_1:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '+'

					s += m_add_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_2:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '-'

					s += m_sub_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_3:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '*'

					s += m_mul_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_4:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '/'

					s += m_div_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_5:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '%'

					s += m_mod_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_6:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '&'

					s += m_and_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_7:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '|'

					s += m_or_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_8:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '^'

					s += m_xor_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_9:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '<<'

					s += m_lsh_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_10:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: right-shift

					s += m_right_shift.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_11:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '=='

					s += m_eq_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_12:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '!='

					s += m_neq_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_13:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '>'

					s += m_gt_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_14:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '<'

					s += m_lt_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_15:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '>='

					s += m_gteq_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_16:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '<='

					s += m_lteq_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule overloadable-binary-operator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "overloadable_binary_operator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_overloadable_binary_operator_1:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '+'

					s += "add_op";
				break;
				case production_kind.g_overloadable_binary_operator_2:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '-'

					s += "sub_op";
				break;
				case production_kind.g_overloadable_binary_operator_3:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '*'

					s += "mul_op";
				break;
				case production_kind.g_overloadable_binary_operator_4:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '/'

					s += "div_op";
				break;
				case production_kind.g_overloadable_binary_operator_5:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '%'

					s += "mod_op";
				break;
				case production_kind.g_overloadable_binary_operator_6:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '&'

					s += "and_op";
				break;
				case production_kind.g_overloadable_binary_operator_7:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '|'

					s += "or_op";
				break;
				case production_kind.g_overloadable_binary_operator_8:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '^'

					s += "xor_op";
				break;
				case production_kind.g_overloadable_binary_operator_9:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '<<'

					s += "lsh_op";
				break;
				case production_kind.g_overloadable_binary_operator_10:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: right-shift

					s += m_right_shift.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_overloadable_binary_operator_11:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '=='

					s += "eq_op";
				break;
				case production_kind.g_overloadable_binary_operator_12:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '!='

					s += "neq_op";
				break;
				case production_kind.g_overloadable_binary_operator_13:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '>'

					s += "gt_op";
				break;
				case production_kind.g_overloadable_binary_operator_14:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '<'

					s += "lt_op";
				break;
				case production_kind.g_overloadable_binary_operator_15:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '>='

					s += "gteq_op";
				break;
				case production_kind.g_overloadable_binary_operator_16:
					// emit syntax tree node associated with production
					// overloadable-binary-operator: '<='

					s += "lteq_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule overloadable-binary-operator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule overloadable-binary-operator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			overloadable_binary_operator.production_kind kind = (overloadable_binary_operator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_1:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '+'

						m_add_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_2:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '-'

						m_sub_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_3:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '*'

						m_mul_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_4:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '/'

						m_div_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_5:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '%'

						m_mod_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_6:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '&'

						m_and_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_7:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '|'

						m_or_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_8:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '^'

						m_xor_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_9:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<<'

						m_lsh_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_10:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: right-shift

						m_right_shift.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_11:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '=='

						m_eq_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_12:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '!='

						m_neq_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_13:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '>'

						m_gt_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_14:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<'

						m_lt_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_15:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '>='

						m_gteq_op.Visit (visitor, appData);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_16:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<='

						m_lteq_op.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_add_op?.reparent (this);
			m_sub_op?.reparent (this);
			m_mul_op?.reparent (this);
			m_div_op?.reparent (this);
			m_mod_op?.reparent (this);
			m_and_op?.reparent (this);
			m_or_op?.reparent (this);
			m_xor_op?.reparent (this);
			m_lsh_op?.reparent (this);
			m_right_shift?.reparent (this);
			m_eq_op?.reparent (this);
			m_neq_op?.reparent (this);
			m_gt_op?.reparent (this);
			m_lt_op?.reparent (this);
			m_gteq_op?.reparent (this);
			m_lteq_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule overloadable-binary-operator
		//

		public void _init ()
		{
			m_add_op = null;
			m_sub_op = null;
			m_mul_op = null;
			m_div_op = null;
			m_mod_op = null;
			m_and_op = null;
			m_or_op = null;
			m_xor_op = null;
			m_lsh_op = null;
			m_right_shift = null;
			m_eq_op = null;
			m_neq_op = null;
			m_gt_op = null;
			m_lt_op = null;
			m_gteq_op = null;
			m_lteq_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule overloadable-binary-operator

		// counter of all nodes associated with syntax rule overloadable-binary-operator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule overloadable-binary-operator
		[DataMember (Name = "m_add_op")] public SyntaxTreeToken m_add_op { get; private set; }
		[DataMember (Name = "m_sub_op")] public SyntaxTreeToken m_sub_op { get; private set; }
		[DataMember (Name = "m_mul_op")] public SyntaxTreeToken m_mul_op { get; private set; }
		[DataMember (Name = "m_div_op")] public SyntaxTreeToken m_div_op { get; private set; }
		[DataMember (Name = "m_mod_op")] public SyntaxTreeToken m_mod_op { get; private set; }
		[DataMember (Name = "m_and_op")] public SyntaxTreeToken m_and_op { get; private set; }
		[DataMember (Name = "m_or_op")] public SyntaxTreeToken m_or_op { get; private set; }
		[DataMember (Name = "m_xor_op")] public SyntaxTreeToken m_xor_op { get; private set; }
		[DataMember (Name = "m_lsh_op")] public SyntaxTreeToken m_lsh_op { get; private set; }
		[DataMember (Name = "m_right_shift")] public right_shift m_right_shift { get; private set; }
		[DataMember (Name = "m_eq_op")] public SyntaxTreeToken m_eq_op { get; private set; }
		[DataMember (Name = "m_neq_op")] public SyntaxTreeToken m_neq_op { get; private set; }
		[DataMember (Name = "m_gt_op")] public SyntaxTreeToken m_gt_op { get; private set; }
		[DataMember (Name = "m_lt_op")] public SyntaxTreeToken m_lt_op { get; private set; }
		[DataMember (Name = "m_gteq_op")] public SyntaxTreeToken m_gteq_op { get; private set; }
		[DataMember (Name = "m_lteq_op")] public SyntaxTreeToken m_lteq_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule overloadable-binary-operator

		// delegate function (callback) prototype associated with syntax rule overloadable-binary-operator
		public delegate bool overloadable_binary_operator_Callback (SyntaxTreeCallbackReason reason, overloadable_binary_operator.production_kind kind, overloadable_binary_operator p_overloadable_binary_operator);

		// event associated with syntax rule overloadable-binary-operator
		public event overloadable_binary_operator_Callback overloadable_binary_operator_Event;

		// event trigger associated with syntax rule overloadable-binary-operator
		public bool Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason reason, overloadable_binary_operator.production_kind kind, overloadable_binary_operator p_overloadable_binary_operator)
		{
			bool? status = overloadable_binary_operator_Event?.Invoke (reason, kind, p_overloadable_binary_operator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule overloadable-binary-operator
		//
		// traverse syntax tree node associated with any production of syntax rule overloadable-binary-operator
		//

		public void Traverse (overloadable_binary_operator p_overloadable_binary_operator)
		{
			if (p_overloadable_binary_operator.isLocked())
				return;
			p_overloadable_binary_operator.dolock();
			overloadable_binary_operator.production_kind kind = (overloadable_binary_operator.production_kind) p_overloadable_binary_operator.kind;
			p_overloadable_binary_operator.turn_reset ();
			if (Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_overloadable_binary_operator))
			switch (kind)
			{
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_1:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '+'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_2:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '-'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_3:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '*'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_4:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '/'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_5:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '%'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_6:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '&'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_7:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '|'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_8:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '^'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_9:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<<'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_10:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: right-shift

					if (Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_overloadable_binary_operator))
						Traverse (p_overloadable_binary_operator.m_right_shift);
					p_overloadable_binary_operator.turn_inc ();
					Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_overloadable_binary_operator);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_11:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '=='

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_12:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '!='

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_13:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '>'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_14:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<'

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_15:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '>='

				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_16:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<='

				break;
			}
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_overloadable_binary_operator);
			p_overloadable_binary_operator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule overloadable-binary-operator
		//

		public void TraverseCommon (overloadable_binary_operator p_overloadable_binary_operator)
		{
			overloadable_binary_operator.production_kind kind = (overloadable_binary_operator.production_kind) p_overloadable_binary_operator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_overloadable_binary_operator))
			switch (kind)
			{
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_1:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '+'

						TraverseCommon (p_overloadable_binary_operator.m_add_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_2:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '-'

						TraverseCommon (p_overloadable_binary_operator.m_sub_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_3:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '*'

						TraverseCommon (p_overloadable_binary_operator.m_mul_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_4:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '/'

						TraverseCommon (p_overloadable_binary_operator.m_div_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_5:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '%'

						TraverseCommon (p_overloadable_binary_operator.m_mod_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_6:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '&'

						TraverseCommon (p_overloadable_binary_operator.m_and_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_7:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '|'

						TraverseCommon (p_overloadable_binary_operator.m_or_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_8:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '^'

						TraverseCommon (p_overloadable_binary_operator.m_xor_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_9:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<<'

						TraverseCommon (p_overloadable_binary_operator.m_lsh_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_10:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: right-shift

						TraverseCommon (p_overloadable_binary_operator.m_right_shift);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_11:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '=='

						TraverseCommon (p_overloadable_binary_operator.m_eq_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_12:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '!='

						TraverseCommon (p_overloadable_binary_operator.m_neq_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_13:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '>'

						TraverseCommon (p_overloadable_binary_operator.m_gt_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_14:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<'

						TraverseCommon (p_overloadable_binary_operator.m_lt_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_15:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '>='

						TraverseCommon (p_overloadable_binary_operator.m_gteq_op);
				break;
				case overloadable_binary_operator.production_kind.g_overloadable_binary_operator_16:
					// traverse syntax tree node associated with production
					// overloadable-binary-operator: '<='

						TraverseCommon (p_overloadable_binary_operator.m_lteq_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_overloadable_binary_operator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule overloadable-binary-operator

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '+'

		//

		public overloadable_binary_operator overloadable_binary_operator_1 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 1);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_1, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '-'

		//

		public overloadable_binary_operator overloadable_binary_operator_2 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 2);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_2, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '*'

		//

		public overloadable_binary_operator overloadable_binary_operator_3 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 3);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_3, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '/'

		//

		public overloadable_binary_operator overloadable_binary_operator_4 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 4);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_4, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '%'

		//

		public overloadable_binary_operator overloadable_binary_operator_5 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 5);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_5, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '&'

		//

		public overloadable_binary_operator overloadable_binary_operator_6 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 6);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_6, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '|'

		//

		public overloadable_binary_operator overloadable_binary_operator_7 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 7);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_7, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '^'

		//

		public overloadable_binary_operator overloadable_binary_operator_8 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 8);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_8, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '<<'

		//

		public overloadable_binary_operator overloadable_binary_operator_9 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 9);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_9, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: right-shift

		//

		public overloadable_binary_operator overloadable_binary_operator_10 (right_shift p_right_shift)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_right_shift);
			p_right_shift.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_10, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '=='

		//

		public overloadable_binary_operator overloadable_binary_operator_11 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 11);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_11, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '!='

		//

		public overloadable_binary_operator overloadable_binary_operator_12 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 12);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_12, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '>'

		//

		public overloadable_binary_operator overloadable_binary_operator_13 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 13);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_13, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '<'

		//

		public overloadable_binary_operator overloadable_binary_operator_14 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 14);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_14, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '>='

		//

		public overloadable_binary_operator overloadable_binary_operator_15 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 15);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_15, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-binary-operator: '<='

		//

		public overloadable_binary_operator overloadable_binary_operator_16 (SyntaxTreeToken p_token)
		{
			overloadable_binary_operator p_overloadable_binary_operator_ref = new overloadable_binary_operator(p_token, 16);
			p_token.parent = p_overloadable_binary_operator_ref;
			Raise_overloadable_binary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_binary_operator.production_kind.g_overloadable_binary_operator_16, p_overloadable_binary_operator_ref);
			return p_overloadable_binary_operator_ref;
		}
		#endregion
	};
}
