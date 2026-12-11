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
	// class associated with syntax rule goto-statement
	//

	[DataContract]
	public class	goto_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule goto-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule goto-statement
		{
			g_goto_statement_1 = 1,	// goto identifier ';'

			g_goto_statement_2 = 2,	// goto case constant-expression ';'

			g_goto_statement_3 = 3,	// goto default ';'

		};
		#endregion
		#region production markers associated with the syntax rule goto-statement

		// markers associated with production: goto-statement -> goto identifier ';'

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};

		// markers associated with production: goto-statement -> goto case constant-expression ';'

		public enum production_marker_2 : ushort
		{
			m_constant_expression,
			final
		};

		// markers associated with production: goto-statement -> goto default ';'

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule goto-statement

		// Constructor declaration(s) associated with production(s) of syntax rule goto-statement

		//
		// Constructor associated with the following production(s)
		// goto-statement -> goto identifier ';'

		//

		public goto_statement (SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._goto_statement_ID, (uint) production_kind.g_goto_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_goto = p_token;
			children[1] = m_identifier = p_identifier;
			children[2] = m_semicolon = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// goto-statement -> goto case constant-expression ';'

		//

		public goto_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, constant_expression p_constant_expression, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._goto_statement_ID, (uint) production_kind.g_goto_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_goto = p_token;
			children[1] = m_case = p_token_1;
			children[2] = m_constant_expression = p_constant_expression;
			children[3] = m_semicolon = p_token_2;
		}

		//
		// Constructor associated with the following production(s)
		// goto-statement -> goto default ';'

		//

		public goto_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._goto_statement_ID, (uint) production_kind.g_goto_statement_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_goto = p_token;
			children[1] = m_default = p_token_1;
			children[2] = m_semicolon = p_token_2;
		}

		public goto_statement () { }

		// Copy constructor

		public goto_statement (goto_statement p_goto_statement) : base (p_goto_statement.id, p_goto_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_goto_statement.appInfo;
			switch ((production_kind) p_goto_statement.kind)
			{
				case production_kind.g_goto_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_goto = (p_goto_statement.m_goto != null) ? new SyntaxTreeToken (p_goto_statement.m_goto) : null) != null) m_goto.parent = this;
					if ((children [1] = m_identifier = (p_goto_statement.m_identifier != null) ? new identifier (p_goto_statement.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [2] = m_semicolon = (p_goto_statement.m_semicolon != null) ? new SyntaxTreeToken (p_goto_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_goto_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_goto = (p_goto_statement.m_goto != null) ? new SyntaxTreeToken (p_goto_statement.m_goto) : null) != null) m_goto.parent = this;
					if ((children [1] = m_case = (p_goto_statement.m_case != null) ? new SyntaxTreeToken (p_goto_statement.m_case) : null) != null) m_case.parent = this;
					if ((children [2] = m_constant_expression = (p_goto_statement.m_constant_expression != null) ? new constant_expression (p_goto_statement.m_constant_expression) : null) != null) m_constant_expression.parent = this;
					if ((children [3] = m_semicolon = (p_goto_statement.m_semicolon != null) ? new SyntaxTreeToken (p_goto_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_goto_statement_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_goto = (p_goto_statement.m_goto != null) ? new SyntaxTreeToken (p_goto_statement.m_goto) : null) != null) m_goto.parent = this;
					if ((children [1] = m_default = (p_goto_statement.m_default != null) ? new SyntaxTreeToken (p_goto_statement.m_default) : null) != null) m_default.parent = this;
					if ((children [2] = m_semicolon = (p_goto_statement.m_semicolon != null) ? new SyntaxTreeToken (p_goto_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "goto_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new goto_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_goto?.Dispose ();
			m_identifier?.Dispose ();
			m_semicolon?.Dispose ();
			m_case?.Dispose ();
			m_constant_expression?.Dispose ();
			m_default?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule goto-statement

		// Content changing function(s) associated with production(s) of syntax rule goto-statement

		//
		// Content changing function associated with following production(s)
		// goto-statement -> goto identifier ';'

		//

		public void change(SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_goto_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_goto = p_token;
			children [1] = m_identifier = p_identifier;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// goto-statement -> goto case constant-expression ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, constant_expression p_constant_expression, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_goto_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_goto = p_token;
			children [1] = m_case = p_token_1;
			children [2] = m_constant_expression = p_constant_expression;
			children [3] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// goto-statement -> goto default ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_goto_statement_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_goto = p_token;
			children [1] = m_default = p_token_1;
			children [2] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule goto-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_goto != null) && m_goto.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				(m_case != null) && m_case.checkInclusion (element) ||
				(m_constant_expression != null) && m_constant_expression.checkInclusion (element) ||
				(m_default != null) && m_default.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule goto-statement

		//
		// emit production tree node associated with any production of syntax rule goto-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_goto_statement_1:
					// emit syntax tree node associated with production
					// goto-statement: goto identifier ';'

					s += m_goto.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_goto_statement_2:
					// emit syntax tree node associated with production
					// goto-statement: goto case constant-expression ';'

					s += m_goto.Emit (depth - 1);
					s += " ";
					s += m_case.Emit (depth - 1);
					s += " ";
					s += m_constant_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_goto_statement_3:
					// emit syntax tree node associated with production
					// goto-statement: goto default ';'

					s += m_goto.Emit (depth - 1);
					s += " ";
					s += m_default.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule goto-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "goto_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_goto_statement_1:
					// emit syntax tree node associated with production
					// goto-statement: goto identifier ';'

					s += "goto";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_goto_statement_2:
					// emit syntax tree node associated with production
					// goto-statement: goto case constant-expression ';'

					s += "goto";
					s += ' ';
					s += "case";
					s += ' ';
					s += m_constant_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_goto_statement_3:
					// emit syntax tree node associated with production
					// goto-statement: goto default ';'

					s += "goto";
					s += ' ';
					s += "default";
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule goto-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule goto-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			goto_statement.production_kind kind = (goto_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case goto_statement.production_kind.g_goto_statement_1:
					// traverse syntax tree node associated with production
					// goto-statement: goto identifier ';'

						m_goto.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case goto_statement.production_kind.g_goto_statement_2:
					// traverse syntax tree node associated with production
					// goto-statement: goto case constant-expression ';'

						m_goto.Visit (visitor, appData);
						m_case.Visit (visitor, appData);
						m_constant_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case goto_statement.production_kind.g_goto_statement_3:
					// traverse syntax tree node associated with production
					// goto-statement: goto default ';'

						m_goto.Visit (visitor, appData);
						m_default.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_goto?.reparent (this);
			m_identifier?.reparent (this);
			m_semicolon?.reparent (this);
			m_case?.reparent (this);
			m_constant_expression?.reparent (this);
			m_default?.reparent (this);
		}

		//
		// initialize object associated with syntax rule goto-statement
		//

		public void _init ()
		{
			m_goto = null;
			m_identifier = null;
			m_semicolon = null;
			m_case = null;
			m_constant_expression = null;
			m_default = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule goto-statement

		// counter of all nodes associated with syntax rule goto-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule goto-statement
		[DataMember (Name = "m_goto")] public SyntaxTreeToken m_goto { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		[DataMember (Name = "m_case")] public SyntaxTreeToken m_case { get; private set; }
		[DataMember (Name = "m_constant_expression")] public constant_expression m_constant_expression { get; private set; }
		[DataMember (Name = "m_default")] public SyntaxTreeToken m_default { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule goto-statement

		// delegate function (callback) prototype associated with syntax rule goto-statement
		public delegate bool goto_statement_Callback (SyntaxTreeCallbackReason reason, goto_statement.production_kind kind, goto_statement p_goto_statement);

		// event associated with syntax rule goto-statement
		public event goto_statement_Callback goto_statement_Event;

		// event trigger associated with syntax rule goto-statement
		public bool Raise_goto_statement_Event (SyntaxTreeCallbackReason reason, goto_statement.production_kind kind, goto_statement p_goto_statement)
		{
			bool? status = goto_statement_Event?.Invoke (reason, kind, p_goto_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule goto-statement
		//
		// traverse syntax tree node associated with any production of syntax rule goto-statement
		//

		public void Traverse (goto_statement p_goto_statement)
		{
			if (p_goto_statement.isLocked())
				return;
			p_goto_statement.dolock();
			goto_statement.production_kind kind = (goto_statement.production_kind) p_goto_statement.kind;
			p_goto_statement.turn_reset ();
			if (Raise_goto_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_goto_statement))
			switch (kind)
			{
				case goto_statement.production_kind.g_goto_statement_1:
					// traverse syntax tree node associated with production
					// goto-statement: goto identifier ';'

					if (Raise_goto_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_goto_statement))
						Traverse (p_goto_statement.m_identifier);
					p_goto_statement.turn_inc ();
					Raise_goto_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_goto_statement);
				break;
				case goto_statement.production_kind.g_goto_statement_2:
					// traverse syntax tree node associated with production
					// goto-statement: goto case constant-expression ';'

					if (Raise_goto_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_goto_statement))
						Traverse (p_goto_statement.m_constant_expression);
					p_goto_statement.turn_inc ();
					Raise_goto_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_goto_statement);
				break;
				case goto_statement.production_kind.g_goto_statement_3:
					// traverse syntax tree node associated with production
					// goto-statement: goto default ';'

				break;
			}
			Raise_goto_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_goto_statement);
			p_goto_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule goto-statement
		//

		public void TraverseCommon (goto_statement p_goto_statement)
		{
			goto_statement.production_kind kind = (goto_statement.production_kind) p_goto_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_goto_statement))
			switch (kind)
			{
				case goto_statement.production_kind.g_goto_statement_1:
					// traverse syntax tree node associated with production
					// goto-statement: goto identifier ';'

						TraverseCommon (p_goto_statement.m_goto);
						TraverseCommon (p_goto_statement.m_identifier);
						TraverseCommon (p_goto_statement.m_semicolon);
				break;
				case goto_statement.production_kind.g_goto_statement_2:
					// traverse syntax tree node associated with production
					// goto-statement: goto case constant-expression ';'

						TraverseCommon (p_goto_statement.m_goto);
						TraverseCommon (p_goto_statement.m_case);
						TraverseCommon (p_goto_statement.m_constant_expression);
						TraverseCommon (p_goto_statement.m_semicolon);
				break;
				case goto_statement.production_kind.g_goto_statement_3:
					// traverse syntax tree node associated with production
					// goto-statement: goto default ';'

						TraverseCommon (p_goto_statement.m_goto);
						TraverseCommon (p_goto_statement.m_default);
						TraverseCommon (p_goto_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_goto_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule goto-statement

		//
		// create syntax tree node associated with production
		// goto-statement: goto identifier ';'

		//

		public goto_statement goto_statement_1 (SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1)
		{
			goto_statement p_goto_statement_ref = new goto_statement(p_token, p_identifier, p_token_1);
			p_token.parent = p_goto_statement_ref;
			p_identifier.parent = p_goto_statement_ref;
			p_token_1.parent = p_goto_statement_ref;
			Raise_goto_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, goto_statement.production_kind.g_goto_statement_1, p_goto_statement_ref);
			return p_goto_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// goto-statement: goto case constant-expression ';'

		//

		public goto_statement goto_statement_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, constant_expression p_constant_expression, SyntaxTreeToken p_token_2)
		{
			goto_statement p_goto_statement_ref = new goto_statement(p_token, p_token_1, p_constant_expression, p_token_2);
			p_token.parent = p_goto_statement_ref;
			p_token_1.parent = p_goto_statement_ref;
			p_constant_expression.parent = p_goto_statement_ref;
			p_token_2.parent = p_goto_statement_ref;
			Raise_goto_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, goto_statement.production_kind.g_goto_statement_2, p_goto_statement_ref);
			return p_goto_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// goto-statement: goto default ';'

		//

		public goto_statement goto_statement_3 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2)
		{
			goto_statement p_goto_statement_ref = new goto_statement(p_token, p_token_1, p_token_2);
			p_token.parent = p_goto_statement_ref;
			p_token_1.parent = p_goto_statement_ref;
			p_token_2.parent = p_goto_statement_ref;
			Raise_goto_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, goto_statement.production_kind.g_goto_statement_3, p_goto_statement_ref);
			return p_goto_statement_ref;
		}
		#endregion
	};
}
