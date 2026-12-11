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
	// class associated with syntax rule return-statement
	//

	[DataContract]
	public class	return_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule return-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule return-statement
		{
			g_return_statement_1 = 1,	// return ';'

			g_return_statement_2 = 2,	// return expression ';'

			g_return_statement_3 = 3,	// return ref variable-reference ';'

		};
		#endregion
		#region production markers associated with the syntax rule return-statement

		// markers associated with production: return-statement -> return ';'

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: return-statement -> return expression ';'

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: return-statement -> return ref variable-reference ';'

		public enum production_marker_3 : ushort
		{
			m_variable_reference,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule return-statement

		// Constructor declaration(s) associated with production(s) of syntax rule return-statement

		//
		// Constructor associated with the following production(s)
		// return-statement -> return ';'

		//

		public return_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._return_statement_ID, (uint) production_kind.g_return_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_return = p_token;
			children[1] = m_semicolon = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// return-statement -> return expression ';'

		//

		public return_statement (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._return_statement_ID, (uint) production_kind.g_return_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_return = p_token;
			children[1] = m_expression = p_expression;
			children[2] = m_semicolon = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// return-statement -> return ref variable-reference ';'

		//

		public return_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, variable_reference p_variable_reference, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._return_statement_ID, (uint) production_kind.g_return_statement_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_return = p_token;
			children[1] = m_ref = p_token_1;
			children[2] = m_variable_reference = p_variable_reference;
			children[3] = m_semicolon = p_token_2;
		}

		public return_statement () { }

		// Copy constructor

		public return_statement (return_statement p_return_statement) : base (p_return_statement.id, p_return_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_return_statement.appInfo;
			switch ((production_kind) p_return_statement.kind)
			{
				case production_kind.g_return_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_return = (p_return_statement.m_return != null) ? new SyntaxTreeToken (p_return_statement.m_return) : null) != null) m_return.parent = this;
					if ((children [1] = m_semicolon = (p_return_statement.m_semicolon != null) ? new SyntaxTreeToken (p_return_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_return_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_return = (p_return_statement.m_return != null) ? new SyntaxTreeToken (p_return_statement.m_return) : null) != null) m_return.parent = this;
					if ((children [1] = m_expression = (p_return_statement.m_expression != null) ? new expression (p_return_statement.m_expression) : null) != null) m_expression.parent = this;
					if ((children [2] = m_semicolon = (p_return_statement.m_semicolon != null) ? new SyntaxTreeToken (p_return_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_return_statement_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_return = (p_return_statement.m_return != null) ? new SyntaxTreeToken (p_return_statement.m_return) : null) != null) m_return.parent = this;
					if ((children [1] = m_ref = (p_return_statement.m_ref != null) ? new SyntaxTreeToken (p_return_statement.m_ref) : null) != null) m_ref.parent = this;
					if ((children [2] = m_variable_reference = (p_return_statement.m_variable_reference != null) ? new variable_reference (p_return_statement.m_variable_reference) : null) != null) m_variable_reference.parent = this;
					if ((children [3] = m_semicolon = (p_return_statement.m_semicolon != null) ? new SyntaxTreeToken (p_return_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "return_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new return_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_return?.Dispose ();
			m_semicolon?.Dispose ();
			m_expression?.Dispose ();
			m_ref?.Dispose ();
			m_variable_reference?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule return-statement

		// Content changing function(s) associated with production(s) of syntax rule return-statement

		//
		// Content changing function associated with following production(s)
		// return-statement -> return ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_return_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_return = p_token;
			children [1] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// return-statement -> return expression ';'

		//

		public void change(SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_return_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_return = p_token;
			children [1] = m_expression = p_expression;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// return-statement -> return ref variable-reference ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, variable_reference p_variable_reference, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_return_statement_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_return = p_token;
			children [1] = m_ref = p_token_1;
			children [2] = m_variable_reference = p_variable_reference;
			children [3] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule return-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_return != null) && m_return.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				(m_variable_reference != null) && m_variable_reference.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule return-statement

		//
		// emit production tree node associated with any production of syntax rule return-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_return_statement_1:
					// emit syntax tree node associated with production
					// return-statement: return ';'

					s += m_return.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_return_statement_2:
					// emit syntax tree node associated with production
					// return-statement: return expression ';'

					s += m_return.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_return_statement_3:
					// emit syntax tree node associated with production
					// return-statement: return ref variable-reference ';'

					s += m_return.Emit (depth - 1);
					s += " ";
					s += m_ref.Emit (depth - 1);
					s += " ";
					s += m_variable_reference.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule return-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "return_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_return_statement_1:
					// emit syntax tree node associated with production
					// return-statement: return ';'

					s += "return";
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_return_statement_2:
					// emit syntax tree node associated with production
					// return-statement: return expression ';'

					s += "return";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_return_statement_3:
					// emit syntax tree node associated with production
					// return-statement: return ref variable-reference ';'

					s += "return";
					s += ' ';
					s += "ref";
					s += ' ';
					s += m_variable_reference.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule return-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule return-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			return_statement.production_kind kind = (return_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case return_statement.production_kind.g_return_statement_1:
					// traverse syntax tree node associated with production
					// return-statement: return ';'

						m_return.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case return_statement.production_kind.g_return_statement_2:
					// traverse syntax tree node associated with production
					// return-statement: return expression ';'

						m_return.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case return_statement.production_kind.g_return_statement_3:
					// traverse syntax tree node associated with production
					// return-statement: return ref variable-reference ';'

						m_return.Visit (visitor, appData);
						m_ref.Visit (visitor, appData);
						m_variable_reference.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_return?.reparent (this);
			m_semicolon?.reparent (this);
			m_expression?.reparent (this);
			m_ref?.reparent (this);
			m_variable_reference?.reparent (this);
		}

		//
		// initialize object associated with syntax rule return-statement
		//

		public void _init ()
		{
			m_return = null;
			m_semicolon = null;
			m_expression = null;
			m_ref = null;
			m_variable_reference = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule return-statement

		// counter of all nodes associated with syntax rule return-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule return-statement
		[DataMember (Name = "m_return")] public SyntaxTreeToken m_return { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		[DataMember (Name = "m_variable_reference")] public variable_reference m_variable_reference { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule return-statement

		// delegate function (callback) prototype associated with syntax rule return-statement
		public delegate bool return_statement_Callback (SyntaxTreeCallbackReason reason, return_statement.production_kind kind, return_statement p_return_statement);

		// event associated with syntax rule return-statement
		public event return_statement_Callback return_statement_Event;

		// event trigger associated with syntax rule return-statement
		public bool Raise_return_statement_Event (SyntaxTreeCallbackReason reason, return_statement.production_kind kind, return_statement p_return_statement)
		{
			bool? status = return_statement_Event?.Invoke (reason, kind, p_return_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule return-statement
		//
		// traverse syntax tree node associated with any production of syntax rule return-statement
		//

		public void Traverse (return_statement p_return_statement)
		{
			if (p_return_statement.isLocked())
				return;
			p_return_statement.dolock();
			return_statement.production_kind kind = (return_statement.production_kind) p_return_statement.kind;
			p_return_statement.turn_reset ();
			if (Raise_return_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_return_statement))
			switch (kind)
			{
				case return_statement.production_kind.g_return_statement_1:
					// traverse syntax tree node associated with production
					// return-statement: return ';'

				break;
				case return_statement.production_kind.g_return_statement_2:
					// traverse syntax tree node associated with production
					// return-statement: return expression ';'

					if (Raise_return_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_return_statement))
						Traverse (p_return_statement.m_expression);
					p_return_statement.turn_inc ();
					Raise_return_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_return_statement);
				break;
				case return_statement.production_kind.g_return_statement_3:
					// traverse syntax tree node associated with production
					// return-statement: return ref variable-reference ';'

					if (Raise_return_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_return_statement))
						Traverse (p_return_statement.m_variable_reference);
					p_return_statement.turn_inc ();
					Raise_return_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_return_statement);
				break;
			}
			Raise_return_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_return_statement);
			p_return_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule return-statement
		//

		public void TraverseCommon (return_statement p_return_statement)
		{
			return_statement.production_kind kind = (return_statement.production_kind) p_return_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_return_statement))
			switch (kind)
			{
				case return_statement.production_kind.g_return_statement_1:
					// traverse syntax tree node associated with production
					// return-statement: return ';'

						TraverseCommon (p_return_statement.m_return);
						TraverseCommon (p_return_statement.m_semicolon);
				break;
				case return_statement.production_kind.g_return_statement_2:
					// traverse syntax tree node associated with production
					// return-statement: return expression ';'

						TraverseCommon (p_return_statement.m_return);
						TraverseCommon (p_return_statement.m_expression);
						TraverseCommon (p_return_statement.m_semicolon);
				break;
				case return_statement.production_kind.g_return_statement_3:
					// traverse syntax tree node associated with production
					// return-statement: return ref variable-reference ';'

						TraverseCommon (p_return_statement.m_return);
						TraverseCommon (p_return_statement.m_ref);
						TraverseCommon (p_return_statement.m_variable_reference);
						TraverseCommon (p_return_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_return_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule return-statement

		//
		// create syntax tree node associated with production
		// return-statement: return ';'

		//

		public return_statement return_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			return_statement p_return_statement_ref = new return_statement(p_token, p_token_1);
			p_token.parent = p_return_statement_ref;
			p_token_1.parent = p_return_statement_ref;
			Raise_return_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, return_statement.production_kind.g_return_statement_1, p_return_statement_ref);
			return p_return_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// return-statement: return expression ';'

		//

		public return_statement return_statement_2 (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			return_statement p_return_statement_ref = new return_statement(p_token, p_expression, p_token_1);
			p_token.parent = p_return_statement_ref;
			p_expression.parent = p_return_statement_ref;
			p_token_1.parent = p_return_statement_ref;
			Raise_return_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, return_statement.production_kind.g_return_statement_2, p_return_statement_ref);
			return p_return_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// return-statement: return ref variable-reference ';'

		//

		public return_statement return_statement_3 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, variable_reference p_variable_reference, SyntaxTreeToken p_token_2)
		{
			return_statement p_return_statement_ref = new return_statement(p_token, p_token_1, p_variable_reference, p_token_2);
			p_token.parent = p_return_statement_ref;
			p_token_1.parent = p_return_statement_ref;
			p_variable_reference.parent = p_return_statement_ref;
			p_token_2.parent = p_return_statement_ref;
			Raise_return_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, return_statement.production_kind.g_return_statement_3, p_return_statement_ref);
			return p_return_statement_ref;
		}
		#endregion
	};
}
