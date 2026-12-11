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
	// class associated with syntax rule embedded-statement
	//

	[DataContract]
	public class	embedded_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule embedded-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule embedded-statement
		{
			g_embedded_statement_1 = 1,	// block

			g_embedded_statement_2 = 2,	// empty-statement

			g_embedded_statement_3 = 3,	// expression-statement

			g_embedded_statement_4 = 4,	// selection-statement

			g_embedded_statement_5 = 5,	// iteration-statement

			g_embedded_statement_6 = 6,	// jump-statement

			g_embedded_statement_7 = 7,	// try-statement

			g_embedded_statement_8 = 8,	// checked-statement

			g_embedded_statement_9 = 9,	// unchecked-statement

			g_embedded_statement_10 = 10,	// lock-statement

			g_embedded_statement_11 = 11,	// using-statement

			g_embedded_statement_12 = 12,	// yield-statement

			g_embedded_statement_13 = 13,	// unsafe-statement

			g_embedded_statement_14 = 14,	// fixed-statement

		};
		#endregion
		#region production markers associated with the syntax rule embedded-statement

		// markers associated with production: embedded-statement -> block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};

		// markers associated with production: embedded-statement -> empty-statement

		public enum production_marker_2 : ushort
		{
			m_empty_statement,
			final
		};

		// markers associated with production: embedded-statement -> expression-statement

		public enum production_marker_3 : ushort
		{
			m_expression_statement,
			final
		};

		// markers associated with production: embedded-statement -> selection-statement

		public enum production_marker_4 : ushort
		{
			m_selection_statement,
			final
		};

		// markers associated with production: embedded-statement -> iteration-statement

		public enum production_marker_5 : ushort
		{
			m_iteration_statement,
			final
		};

		// markers associated with production: embedded-statement -> jump-statement

		public enum production_marker_6 : ushort
		{
			m_jump_statement,
			final
		};

		// markers associated with production: embedded-statement -> try-statement

		public enum production_marker_7 : ushort
		{
			m_try_statement,
			final
		};

		// markers associated with production: embedded-statement -> checked-statement

		public enum production_marker_8 : ushort
		{
			m_checked_statement,
			final
		};

		// markers associated with production: embedded-statement -> unchecked-statement

		public enum production_marker_9 : ushort
		{
			m_unchecked_statement,
			final
		};

		// markers associated with production: embedded-statement -> lock-statement

		public enum production_marker_10 : ushort
		{
			m_lock_statement,
			final
		};

		// markers associated with production: embedded-statement -> using-statement

		public enum production_marker_11 : ushort
		{
			m_using_statement,
			final
		};

		// markers associated with production: embedded-statement -> yield-statement

		public enum production_marker_12 : ushort
		{
			m_yield_statement,
			final
		};

		// markers associated with production: embedded-statement -> unsafe-statement

		public enum production_marker_13 : ushort
		{
			m_unsafe_statement,
			final
		};

		// markers associated with production: embedded-statement -> fixed-statement

		public enum production_marker_14 : ushort
		{
			m_fixed_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule embedded-statement

		// Constructor declaration(s) associated with production(s) of syntax rule embedded-statement

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> block

		//

		public embedded_statement (block p_block) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_block = p_block;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> empty-statement

		//

		public embedded_statement (empty_statement p_empty_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_empty_statement = p_empty_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> expression-statement

		//

		public embedded_statement (expression_statement p_expression_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression_statement = p_expression_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> selection-statement

		//

		public embedded_statement (selection_statement p_selection_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_selection_statement = p_selection_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> iteration-statement

		//

		public embedded_statement (iteration_statement p_iteration_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_iteration_statement = p_iteration_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> jump-statement

		//

		public embedded_statement (jump_statement p_jump_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_jump_statement = p_jump_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> try-statement

		//

		public embedded_statement (try_statement p_try_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_try_statement = p_try_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> checked-statement

		//

		public embedded_statement (checked_statement p_checked_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_8)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_checked_statement = p_checked_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> unchecked-statement

		//

		public embedded_statement (unchecked_statement p_unchecked_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_9)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unchecked_statement = p_unchecked_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> lock-statement

		//

		public embedded_statement (lock_statement p_lock_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_10)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_lock_statement = p_lock_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> using-statement

		//

		public embedded_statement (using_statement p_using_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_11)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_using_statement = p_using_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> yield-statement

		//

		public embedded_statement (yield_statement p_yield_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_12)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_yield_statement = p_yield_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> unsafe-statement

		//

		public embedded_statement (unsafe_statement p_unsafe_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_13)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe_statement = p_unsafe_statement;
		}

		//
		// Constructor associated with the following production(s)
		// embedded-statement -> fixed-statement

		//

		public embedded_statement (fixed_statement p_fixed_statement) : base ((uint) ProductionID._embedded_statement_ID, (uint) production_kind.g_embedded_statement_14)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_fixed_statement = p_fixed_statement;
		}

		public embedded_statement () { }

		// Copy constructor

		public embedded_statement (embedded_statement p_embedded_statement) : base (p_embedded_statement.id, p_embedded_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_embedded_statement.appInfo;
			switch ((production_kind) p_embedded_statement.kind)
			{
				case production_kind.g_embedded_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_block = (p_embedded_statement.m_block != null) ? new block (p_embedded_statement.m_block) : null) != null) m_block.parent = this;
					break;
				case production_kind.g_embedded_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_empty_statement = (p_embedded_statement.m_empty_statement != null) ? new empty_statement (p_embedded_statement.m_empty_statement) : null) != null) m_empty_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression_statement = (p_embedded_statement.m_expression_statement != null) ? new expression_statement (p_embedded_statement.m_expression_statement) : null) != null) m_expression_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_selection_statement = (p_embedded_statement.m_selection_statement != null) ? new selection_statement (p_embedded_statement.m_selection_statement) : null) != null) m_selection_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_iteration_statement = (p_embedded_statement.m_iteration_statement != null) ? new iteration_statement (p_embedded_statement.m_iteration_statement) : null) != null) m_iteration_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_jump_statement = (p_embedded_statement.m_jump_statement != null) ? new jump_statement (p_embedded_statement.m_jump_statement) : null) != null) m_jump_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_try_statement = (p_embedded_statement.m_try_statement != null) ? new try_statement (p_embedded_statement.m_try_statement) : null) != null) m_try_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_checked_statement = (p_embedded_statement.m_checked_statement != null) ? new checked_statement (p_embedded_statement.m_checked_statement) : null) != null) m_checked_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unchecked_statement = (p_embedded_statement.m_unchecked_statement != null) ? new unchecked_statement (p_embedded_statement.m_unchecked_statement) : null) != null) m_unchecked_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_10:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_lock_statement = (p_embedded_statement.m_lock_statement != null) ? new lock_statement (p_embedded_statement.m_lock_statement) : null) != null) m_lock_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_11:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_using_statement = (p_embedded_statement.m_using_statement != null) ? new using_statement (p_embedded_statement.m_using_statement) : null) != null) m_using_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_12:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_yield_statement = (p_embedded_statement.m_yield_statement != null) ? new yield_statement (p_embedded_statement.m_yield_statement) : null) != null) m_yield_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_13:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe_statement = (p_embedded_statement.m_unsafe_statement != null) ? new unsafe_statement (p_embedded_statement.m_unsafe_statement) : null) != null) m_unsafe_statement.parent = this;
					break;
				case production_kind.g_embedded_statement_14:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_fixed_statement = (p_embedded_statement.m_fixed_statement != null) ? new fixed_statement (p_embedded_statement.m_fixed_statement) : null) != null) m_fixed_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "embedded_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new embedded_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_block?.Dispose ();
			m_empty_statement?.Dispose ();
			m_expression_statement?.Dispose ();
			m_selection_statement?.Dispose ();
			m_iteration_statement?.Dispose ();
			m_jump_statement?.Dispose ();
			m_try_statement?.Dispose ();
			m_checked_statement?.Dispose ();
			m_unchecked_statement?.Dispose ();
			m_lock_statement?.Dispose ();
			m_using_statement?.Dispose ();
			m_yield_statement?.Dispose ();
			m_unsafe_statement?.Dispose ();
			m_fixed_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule embedded-statement

		// Content changing function(s) associated with production(s) of syntax rule embedded-statement

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> block

		//

		public void change(block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_block = p_block;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> empty-statement

		//

		public void change(empty_statement p_empty_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_empty_statement = p_empty_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> expression-statement

		//

		public void change(expression_statement p_expression_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression_statement = p_expression_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> selection-statement

		//

		public void change(selection_statement p_selection_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_selection_statement = p_selection_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> iteration-statement

		//

		public void change(iteration_statement p_iteration_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_iteration_statement = p_iteration_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> jump-statement

		//

		public void change(jump_statement p_jump_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_jump_statement = p_jump_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> try-statement

		//

		public void change(try_statement p_try_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_try_statement = p_try_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> checked-statement

		//

		public void change(checked_statement p_checked_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_8;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_checked_statement = p_checked_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> unchecked-statement

		//

		public void change(unchecked_statement p_unchecked_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_9;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unchecked_statement = p_unchecked_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> lock-statement

		//

		public void change(lock_statement p_lock_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_10;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_lock_statement = p_lock_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> using-statement

		//

		public void change(using_statement p_using_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_11;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_using_statement = p_using_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> yield-statement

		//

		public void change(yield_statement p_yield_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_12;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_yield_statement = p_yield_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> unsafe-statement

		//

		public void change(unsafe_statement p_unsafe_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_13;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe_statement = p_unsafe_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// embedded-statement -> fixed-statement

		//

		public void change(fixed_statement p_fixed_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_embedded_statement_14;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_fixed_statement = p_fixed_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule embedded-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				(m_empty_statement != null) && m_empty_statement.checkInclusion (element) ||
				(m_expression_statement != null) && m_expression_statement.checkInclusion (element) ||
				(m_selection_statement != null) && m_selection_statement.checkInclusion (element) ||
				(m_iteration_statement != null) && m_iteration_statement.checkInclusion (element) ||
				(m_jump_statement != null) && m_jump_statement.checkInclusion (element) ||
				(m_try_statement != null) && m_try_statement.checkInclusion (element) ||
				(m_checked_statement != null) && m_checked_statement.checkInclusion (element) ||
				(m_unchecked_statement != null) && m_unchecked_statement.checkInclusion (element) ||
				(m_lock_statement != null) && m_lock_statement.checkInclusion (element) ||
				(m_using_statement != null) && m_using_statement.checkInclusion (element) ||
				(m_yield_statement != null) && m_yield_statement.checkInclusion (element) ||
				(m_unsafe_statement != null) && m_unsafe_statement.checkInclusion (element) ||
				(m_fixed_statement != null) && m_fixed_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule embedded-statement

		//
		// emit production tree node associated with any production of syntax rule embedded-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_embedded_statement_1:
					// emit syntax tree node associated with production
					// embedded-statement: block

					s += m_block.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_2:
					// emit syntax tree node associated with production
					// embedded-statement: empty-statement

					s += m_empty_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_3:
					// emit syntax tree node associated with production
					// embedded-statement: expression-statement

					s += m_expression_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_4:
					// emit syntax tree node associated with production
					// embedded-statement: selection-statement

					s += m_selection_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_5:
					// emit syntax tree node associated with production
					// embedded-statement: iteration-statement

					s += m_iteration_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_6:
					// emit syntax tree node associated with production
					// embedded-statement: jump-statement

					s += m_jump_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_7:
					// emit syntax tree node associated with production
					// embedded-statement: try-statement

					s += m_try_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_8:
					// emit syntax tree node associated with production
					// embedded-statement: checked-statement

					s += m_checked_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_9:
					// emit syntax tree node associated with production
					// embedded-statement: unchecked-statement

					s += m_unchecked_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_10:
					// emit syntax tree node associated with production
					// embedded-statement: lock-statement

					s += m_lock_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_11:
					// emit syntax tree node associated with production
					// embedded-statement: using-statement

					s += m_using_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_12:
					// emit syntax tree node associated with production
					// embedded-statement: yield-statement

					s += m_yield_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_13:
					// emit syntax tree node associated with production
					// embedded-statement: unsafe-statement

					s += m_unsafe_statement.Emit (depth - 1);
				break;
				case production_kind.g_embedded_statement_14:
					// emit syntax tree node associated with production
					// embedded-statement: fixed-statement

					s += m_fixed_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule embedded-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "embedded_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_embedded_statement_1:
					// emit syntax tree node associated with production
					// embedded-statement: block

					s += m_block.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_2:
					// emit syntax tree node associated with production
					// embedded-statement: empty-statement

					s += m_empty_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_3:
					// emit syntax tree node associated with production
					// embedded-statement: expression-statement

					s += m_expression_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_4:
					// emit syntax tree node associated with production
					// embedded-statement: selection-statement

					s += m_selection_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_5:
					// emit syntax tree node associated with production
					// embedded-statement: iteration-statement

					s += m_iteration_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_6:
					// emit syntax tree node associated with production
					// embedded-statement: jump-statement

					s += m_jump_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_7:
					// emit syntax tree node associated with production
					// embedded-statement: try-statement

					s += m_try_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_8:
					// emit syntax tree node associated with production
					// embedded-statement: checked-statement

					s += m_checked_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_9:
					// emit syntax tree node associated with production
					// embedded-statement: unchecked-statement

					s += m_unchecked_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_10:
					// emit syntax tree node associated with production
					// embedded-statement: lock-statement

					s += m_lock_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_11:
					// emit syntax tree node associated with production
					// embedded-statement: using-statement

					s += m_using_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_12:
					// emit syntax tree node associated with production
					// embedded-statement: yield-statement

					s += m_yield_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_13:
					// emit syntax tree node associated with production
					// embedded-statement: unsafe-statement

					s += m_unsafe_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_embedded_statement_14:
					// emit syntax tree node associated with production
					// embedded-statement: fixed-statement

					s += m_fixed_statement.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule embedded-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule embedded-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			embedded_statement.production_kind kind = (embedded_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case embedded_statement.production_kind.g_embedded_statement_1:
					// traverse syntax tree node associated with production
					// embedded-statement: block

						m_block.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_2:
					// traverse syntax tree node associated with production
					// embedded-statement: empty-statement

						m_empty_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_3:
					// traverse syntax tree node associated with production
					// embedded-statement: expression-statement

						m_expression_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_4:
					// traverse syntax tree node associated with production
					// embedded-statement: selection-statement

						m_selection_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_5:
					// traverse syntax tree node associated with production
					// embedded-statement: iteration-statement

						m_iteration_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_6:
					// traverse syntax tree node associated with production
					// embedded-statement: jump-statement

						m_jump_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_7:
					// traverse syntax tree node associated with production
					// embedded-statement: try-statement

						m_try_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_8:
					// traverse syntax tree node associated with production
					// embedded-statement: checked-statement

						m_checked_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_9:
					// traverse syntax tree node associated with production
					// embedded-statement: unchecked-statement

						m_unchecked_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_10:
					// traverse syntax tree node associated with production
					// embedded-statement: lock-statement

						m_lock_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_11:
					// traverse syntax tree node associated with production
					// embedded-statement: using-statement

						m_using_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_12:
					// traverse syntax tree node associated with production
					// embedded-statement: yield-statement

						m_yield_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_13:
					// traverse syntax tree node associated with production
					// embedded-statement: unsafe-statement

						m_unsafe_statement.Visit (visitor, appData);
				break;
				case embedded_statement.production_kind.g_embedded_statement_14:
					// traverse syntax tree node associated with production
					// embedded-statement: fixed-statement

						m_fixed_statement.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_block?.reparent (this);
			m_empty_statement?.reparent (this);
			m_expression_statement?.reparent (this);
			m_selection_statement?.reparent (this);
			m_iteration_statement?.reparent (this);
			m_jump_statement?.reparent (this);
			m_try_statement?.reparent (this);
			m_checked_statement?.reparent (this);
			m_unchecked_statement?.reparent (this);
			m_lock_statement?.reparent (this);
			m_using_statement?.reparent (this);
			m_yield_statement?.reparent (this);
			m_unsafe_statement?.reparent (this);
			m_fixed_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule embedded-statement
		//

		public void _init ()
		{
			m_block = null;
			m_empty_statement = null;
			m_expression_statement = null;
			m_selection_statement = null;
			m_iteration_statement = null;
			m_jump_statement = null;
			m_try_statement = null;
			m_checked_statement = null;
			m_unchecked_statement = null;
			m_lock_statement = null;
			m_using_statement = null;
			m_yield_statement = null;
			m_unsafe_statement = null;
			m_fixed_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule embedded-statement

		// counter of all nodes associated with syntax rule embedded-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule embedded-statement
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		[DataMember (Name = "m_empty_statement")] public empty_statement m_empty_statement { get; private set; }
		[DataMember (Name = "m_expression_statement")] public expression_statement m_expression_statement { get; private set; }
		[DataMember (Name = "m_selection_statement")] public selection_statement m_selection_statement { get; private set; }
		[DataMember (Name = "m_iteration_statement")] public iteration_statement m_iteration_statement { get; private set; }
		[DataMember (Name = "m_jump_statement")] public jump_statement m_jump_statement { get; private set; }
		[DataMember (Name = "m_try_statement")] public try_statement m_try_statement { get; private set; }
		[DataMember (Name = "m_checked_statement")] public checked_statement m_checked_statement { get; private set; }
		[DataMember (Name = "m_unchecked_statement")] public unchecked_statement m_unchecked_statement { get; private set; }
		[DataMember (Name = "m_lock_statement")] public lock_statement m_lock_statement { get; private set; }
		[DataMember (Name = "m_using_statement")] public using_statement m_using_statement { get; private set; }
		[DataMember (Name = "m_yield_statement")] public yield_statement m_yield_statement { get; private set; }
		[DataMember (Name = "m_unsafe_statement")] public unsafe_statement m_unsafe_statement { get; private set; }
		[DataMember (Name = "m_fixed_statement")] public fixed_statement m_fixed_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule embedded-statement

		// delegate function (callback) prototype associated with syntax rule embedded-statement
		public delegate bool embedded_statement_Callback (SyntaxTreeCallbackReason reason, embedded_statement.production_kind kind, embedded_statement p_embedded_statement);

		// event associated with syntax rule embedded-statement
		public event embedded_statement_Callback embedded_statement_Event;

		// event trigger associated with syntax rule embedded-statement
		public bool Raise_embedded_statement_Event (SyntaxTreeCallbackReason reason, embedded_statement.production_kind kind, embedded_statement p_embedded_statement)
		{
			bool? status = embedded_statement_Event?.Invoke (reason, kind, p_embedded_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule embedded-statement
		//
		// traverse syntax tree node associated with any production of syntax rule embedded-statement
		//

		public void Traverse (embedded_statement p_embedded_statement)
		{
			if (p_embedded_statement.isLocked())
				return;
			p_embedded_statement.dolock();
			embedded_statement.production_kind kind = (embedded_statement.production_kind) p_embedded_statement.kind;
			p_embedded_statement.turn_reset ();
			if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_embedded_statement))
			switch (kind)
			{
				case embedded_statement.production_kind.g_embedded_statement_1:
					// traverse syntax tree node associated with production
					// embedded-statement: block

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_block);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_2:
					// traverse syntax tree node associated with production
					// embedded-statement: empty-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_empty_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_3:
					// traverse syntax tree node associated with production
					// embedded-statement: expression-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_expression_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_4:
					// traverse syntax tree node associated with production
					// embedded-statement: selection-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_selection_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_5:
					// traverse syntax tree node associated with production
					// embedded-statement: iteration-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_iteration_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_6:
					// traverse syntax tree node associated with production
					// embedded-statement: jump-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_jump_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_7:
					// traverse syntax tree node associated with production
					// embedded-statement: try-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_try_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_8:
					// traverse syntax tree node associated with production
					// embedded-statement: checked-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_checked_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_9:
					// traverse syntax tree node associated with production
					// embedded-statement: unchecked-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_unchecked_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_10:
					// traverse syntax tree node associated with production
					// embedded-statement: lock-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_lock_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_11:
					// traverse syntax tree node associated with production
					// embedded-statement: using-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_using_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_12:
					// traverse syntax tree node associated with production
					// embedded-statement: yield-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_yield_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_13:
					// traverse syntax tree node associated with production
					// embedded-statement: unsafe-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_unsafe_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_14:
					// traverse syntax tree node associated with production
					// embedded-statement: fixed-statement

					if (Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement))
						Traverse (p_embedded_statement.m_fixed_statement);
					p_embedded_statement.turn_inc ();
					Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_embedded_statement);
				break;
			}
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_embedded_statement);
			p_embedded_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule embedded-statement
		//

		public void TraverseCommon (embedded_statement p_embedded_statement)
		{
			embedded_statement.production_kind kind = (embedded_statement.production_kind) p_embedded_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_embedded_statement))
			switch (kind)
			{
				case embedded_statement.production_kind.g_embedded_statement_1:
					// traverse syntax tree node associated with production
					// embedded-statement: block

						TraverseCommon (p_embedded_statement.m_block);
				break;
				case embedded_statement.production_kind.g_embedded_statement_2:
					// traverse syntax tree node associated with production
					// embedded-statement: empty-statement

						TraverseCommon (p_embedded_statement.m_empty_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_3:
					// traverse syntax tree node associated with production
					// embedded-statement: expression-statement

						TraverseCommon (p_embedded_statement.m_expression_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_4:
					// traverse syntax tree node associated with production
					// embedded-statement: selection-statement

						TraverseCommon (p_embedded_statement.m_selection_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_5:
					// traverse syntax tree node associated with production
					// embedded-statement: iteration-statement

						TraverseCommon (p_embedded_statement.m_iteration_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_6:
					// traverse syntax tree node associated with production
					// embedded-statement: jump-statement

						TraverseCommon (p_embedded_statement.m_jump_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_7:
					// traverse syntax tree node associated with production
					// embedded-statement: try-statement

						TraverseCommon (p_embedded_statement.m_try_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_8:
					// traverse syntax tree node associated with production
					// embedded-statement: checked-statement

						TraverseCommon (p_embedded_statement.m_checked_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_9:
					// traverse syntax tree node associated with production
					// embedded-statement: unchecked-statement

						TraverseCommon (p_embedded_statement.m_unchecked_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_10:
					// traverse syntax tree node associated with production
					// embedded-statement: lock-statement

						TraverseCommon (p_embedded_statement.m_lock_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_11:
					// traverse syntax tree node associated with production
					// embedded-statement: using-statement

						TraverseCommon (p_embedded_statement.m_using_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_12:
					// traverse syntax tree node associated with production
					// embedded-statement: yield-statement

						TraverseCommon (p_embedded_statement.m_yield_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_13:
					// traverse syntax tree node associated with production
					// embedded-statement: unsafe-statement

						TraverseCommon (p_embedded_statement.m_unsafe_statement);
				break;
				case embedded_statement.production_kind.g_embedded_statement_14:
					// traverse syntax tree node associated with production
					// embedded-statement: fixed-statement

						TraverseCommon (p_embedded_statement.m_fixed_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_embedded_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule embedded-statement

		//
		// create syntax tree node associated with production
		// embedded-statement: block

		//

		public embedded_statement embedded_statement_1 (block p_block)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_block);
			p_block.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_1, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: empty-statement

		//

		public embedded_statement embedded_statement_2 (empty_statement p_empty_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_empty_statement);
			p_empty_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_2, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: expression-statement

		//

		public embedded_statement embedded_statement_3 (expression_statement p_expression_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_expression_statement);
			p_expression_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_3, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: selection-statement

		//

		public embedded_statement embedded_statement_4 (selection_statement p_selection_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_selection_statement);
			p_selection_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_4, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: iteration-statement

		//

		public embedded_statement embedded_statement_5 (iteration_statement p_iteration_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_iteration_statement);
			p_iteration_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_5, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: jump-statement

		//

		public embedded_statement embedded_statement_6 (jump_statement p_jump_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_jump_statement);
			p_jump_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_6, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: try-statement

		//

		public embedded_statement embedded_statement_7 (try_statement p_try_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_try_statement);
			p_try_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_7, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: checked-statement

		//

		public embedded_statement embedded_statement_8 (checked_statement p_checked_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_checked_statement);
			p_checked_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_8, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: unchecked-statement

		//

		public embedded_statement embedded_statement_9 (unchecked_statement p_unchecked_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_unchecked_statement);
			p_unchecked_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_9, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: lock-statement

		//

		public embedded_statement embedded_statement_10 (lock_statement p_lock_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_lock_statement);
			p_lock_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_10, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: using-statement

		//

		public embedded_statement embedded_statement_11 (using_statement p_using_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_using_statement);
			p_using_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_11, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: yield-statement

		//

		public embedded_statement embedded_statement_12 (yield_statement p_yield_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_yield_statement);
			p_yield_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_12, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: unsafe-statement

		//

		public embedded_statement embedded_statement_13 (unsafe_statement p_unsafe_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_unsafe_statement);
			p_unsafe_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_13, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// embedded-statement: fixed-statement

		//

		public embedded_statement embedded_statement_14 (fixed_statement p_fixed_statement)
		{
			embedded_statement p_embedded_statement_ref = new embedded_statement(p_fixed_statement);
			p_fixed_statement.parent = p_embedded_statement_ref;
			Raise_embedded_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, embedded_statement.production_kind.g_embedded_statement_14, p_embedded_statement_ref);
			return p_embedded_statement_ref;
		}
		#endregion
	};
}
