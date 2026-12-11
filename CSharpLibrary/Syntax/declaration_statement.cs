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
	// class associated with syntax rule declaration-statement
	//

	[DataContract]
	public class	declaration_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule declaration-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule declaration-statement
		{
			g_declaration_statement_1 = 1,	// local-variable-declaration ';'

			g_declaration_statement_2 = 2,	// local-constant-declaration ';'

			g_declaration_statement_3 = 3,	// local-function-declaration

		};
		#endregion
		#region production markers associated with the syntax rule declaration-statement

		// markers associated with production: declaration-statement -> local-variable-declaration ';'

		public enum production_marker_1 : ushort
		{
			m_local_variable_declaration,
			final
		};

		// markers associated with production: declaration-statement -> local-constant-declaration ';'

		public enum production_marker_2 : ushort
		{
			m_local_constant_declaration,
			final
		};

		// markers associated with production: declaration-statement -> local-function-declaration

		public enum production_marker_3 : ushort
		{
			m_local_function_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule declaration-statement

		// Constructor declaration(s) associated with production(s) of syntax rule declaration-statement

		//
		// Constructor associated with the following production(s)
		// declaration-statement -> local-variable-declaration ';'

		//

		public declaration_statement (local_variable_declaration p_local_variable_declaration, SyntaxTreeToken p_token) : base ((uint) ProductionID._declaration_statement_ID, (uint) production_kind.g_declaration_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_local_variable_declaration = p_local_variable_declaration;
			children[1] = m_semicolon = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// declaration-statement -> local-constant-declaration ';'

		//

		public declaration_statement (local_constant_declaration p_local_constant_declaration, SyntaxTreeToken p_token) : base ((uint) ProductionID._declaration_statement_ID, (uint) production_kind.g_declaration_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_local_constant_declaration = p_local_constant_declaration;
			children[1] = m_semicolon = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// declaration-statement -> local-function-declaration

		//

		public declaration_statement (local_function_declaration p_local_function_declaration) : base ((uint) ProductionID._declaration_statement_ID, (uint) production_kind.g_declaration_statement_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_local_function_declaration = p_local_function_declaration;
		}

		public declaration_statement () { }

		// Copy constructor

		public declaration_statement (declaration_statement p_declaration_statement) : base (p_declaration_statement.id, p_declaration_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_declaration_statement.appInfo;
			switch ((production_kind) p_declaration_statement.kind)
			{
				case production_kind.g_declaration_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_local_variable_declaration = (p_declaration_statement.m_local_variable_declaration != null) ? new local_variable_declaration (p_declaration_statement.m_local_variable_declaration) : null) != null) m_local_variable_declaration.parent = this;
					if ((children [1] = m_semicolon = (p_declaration_statement.m_semicolon != null) ? new SyntaxTreeToken (p_declaration_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_declaration_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_local_constant_declaration = (p_declaration_statement.m_local_constant_declaration != null) ? new local_constant_declaration (p_declaration_statement.m_local_constant_declaration) : null) != null) m_local_constant_declaration.parent = this;
					if ((children [1] = m_semicolon = (p_declaration_statement.m_semicolon != null) ? new SyntaxTreeToken (p_declaration_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_declaration_statement_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_local_function_declaration = (p_declaration_statement.m_local_function_declaration != null) ? new local_function_declaration (p_declaration_statement.m_local_function_declaration) : null) != null) m_local_function_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "declaration_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new declaration_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_local_variable_declaration?.Dispose ();
			m_semicolon?.Dispose ();
			m_local_constant_declaration?.Dispose ();
			m_local_function_declaration?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule declaration-statement

		// Content changing function(s) associated with production(s) of syntax rule declaration-statement

		//
		// Content changing function associated with following production(s)
		// declaration-statement -> local-variable-declaration ';'

		//

		public void change(local_variable_declaration p_local_variable_declaration, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_declaration_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_local_variable_declaration = p_local_variable_declaration;
			children [1] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// declaration-statement -> local-constant-declaration ';'

		//

		public void change(local_constant_declaration p_local_constant_declaration, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_declaration_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_local_constant_declaration = p_local_constant_declaration;
			children [1] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// declaration-statement -> local-function-declaration

		//

		public void change(local_function_declaration p_local_function_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_declaration_statement_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_local_function_declaration = p_local_function_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule declaration-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_local_variable_declaration != null) && m_local_variable_declaration.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				(m_local_constant_declaration != null) && m_local_constant_declaration.checkInclusion (element) ||
				(m_local_function_declaration != null) && m_local_function_declaration.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule declaration-statement

		//
		// emit production tree node associated with any production of syntax rule declaration-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_declaration_statement_1:
					// emit syntax tree node associated with production
					// declaration-statement: local-variable-declaration ';'

					s += m_local_variable_declaration.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_declaration_statement_2:
					// emit syntax tree node associated with production
					// declaration-statement: local-constant-declaration ';'

					s += m_local_constant_declaration.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_declaration_statement_3:
					// emit syntax tree node associated with production
					// declaration-statement: local-function-declaration

					s += m_local_function_declaration.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule declaration-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "declaration_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_declaration_statement_1:
					// emit syntax tree node associated with production
					// declaration-statement: local-variable-declaration ';'

					s += m_local_variable_declaration.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_declaration_statement_2:
					// emit syntax tree node associated with production
					// declaration-statement: local-constant-declaration ';'

					s += m_local_constant_declaration.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_declaration_statement_3:
					// emit syntax tree node associated with production
					// declaration-statement: local-function-declaration

					s += m_local_function_declaration.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule declaration-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule declaration-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			declaration_statement.production_kind kind = (declaration_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case declaration_statement.production_kind.g_declaration_statement_1:
					// traverse syntax tree node associated with production
					// declaration-statement: local-variable-declaration ';'

						m_local_variable_declaration.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case declaration_statement.production_kind.g_declaration_statement_2:
					// traverse syntax tree node associated with production
					// declaration-statement: local-constant-declaration ';'

						m_local_constant_declaration.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case declaration_statement.production_kind.g_declaration_statement_3:
					// traverse syntax tree node associated with production
					// declaration-statement: local-function-declaration

						m_local_function_declaration.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_local_variable_declaration?.reparent (this);
			m_semicolon?.reparent (this);
			m_local_constant_declaration?.reparent (this);
			m_local_function_declaration?.reparent (this);
		}

		//
		// initialize object associated with syntax rule declaration-statement
		//

		public void _init ()
		{
			m_local_variable_declaration = null;
			m_semicolon = null;
			m_local_constant_declaration = null;
			m_local_function_declaration = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule declaration-statement

		// counter of all nodes associated with syntax rule declaration-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule declaration-statement
		[DataMember (Name = "m_local_variable_declaration")] public local_variable_declaration m_local_variable_declaration { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		[DataMember (Name = "m_local_constant_declaration")] public local_constant_declaration m_local_constant_declaration { get; private set; }
		[DataMember (Name = "m_local_function_declaration")] public local_function_declaration m_local_function_declaration { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule declaration-statement

		// delegate function (callback) prototype associated with syntax rule declaration-statement
		public delegate bool declaration_statement_Callback (SyntaxTreeCallbackReason reason, declaration_statement.production_kind kind, declaration_statement p_declaration_statement);

		// event associated with syntax rule declaration-statement
		public event declaration_statement_Callback declaration_statement_Event;

		// event trigger associated with syntax rule declaration-statement
		public bool Raise_declaration_statement_Event (SyntaxTreeCallbackReason reason, declaration_statement.production_kind kind, declaration_statement p_declaration_statement)
		{
			bool? status = declaration_statement_Event?.Invoke (reason, kind, p_declaration_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule declaration-statement
		//
		// traverse syntax tree node associated with any production of syntax rule declaration-statement
		//

		public void Traverse (declaration_statement p_declaration_statement)
		{
			if (p_declaration_statement.isLocked())
				return;
			p_declaration_statement.dolock();
			declaration_statement.production_kind kind = (declaration_statement.production_kind) p_declaration_statement.kind;
			p_declaration_statement.turn_reset ();
			if (Raise_declaration_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_declaration_statement))
			switch (kind)
			{
				case declaration_statement.production_kind.g_declaration_statement_1:
					// traverse syntax tree node associated with production
					// declaration-statement: local-variable-declaration ';'

					if (Raise_declaration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_statement))
						Traverse (p_declaration_statement.m_local_variable_declaration);
					p_declaration_statement.turn_inc ();
					Raise_declaration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_statement);
				break;
				case declaration_statement.production_kind.g_declaration_statement_2:
					// traverse syntax tree node associated with production
					// declaration-statement: local-constant-declaration ';'

					if (Raise_declaration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_statement))
						Traverse (p_declaration_statement.m_local_constant_declaration);
					p_declaration_statement.turn_inc ();
					Raise_declaration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_statement);
				break;
				case declaration_statement.production_kind.g_declaration_statement_3:
					// traverse syntax tree node associated with production
					// declaration-statement: local-function-declaration

					if (Raise_declaration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_statement))
						Traverse (p_declaration_statement.m_local_function_declaration);
					p_declaration_statement.turn_inc ();
					Raise_declaration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_statement);
				break;
			}
			Raise_declaration_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_declaration_statement);
			p_declaration_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule declaration-statement
		//

		public void TraverseCommon (declaration_statement p_declaration_statement)
		{
			declaration_statement.production_kind kind = (declaration_statement.production_kind) p_declaration_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_declaration_statement))
			switch (kind)
			{
				case declaration_statement.production_kind.g_declaration_statement_1:
					// traverse syntax tree node associated with production
					// declaration-statement: local-variable-declaration ';'

						TraverseCommon (p_declaration_statement.m_local_variable_declaration);
						TraverseCommon (p_declaration_statement.m_semicolon);
				break;
				case declaration_statement.production_kind.g_declaration_statement_2:
					// traverse syntax tree node associated with production
					// declaration-statement: local-constant-declaration ';'

						TraverseCommon (p_declaration_statement.m_local_constant_declaration);
						TraverseCommon (p_declaration_statement.m_semicolon);
				break;
				case declaration_statement.production_kind.g_declaration_statement_3:
					// traverse syntax tree node associated with production
					// declaration-statement: local-function-declaration

						TraverseCommon (p_declaration_statement.m_local_function_declaration);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_declaration_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule declaration-statement

		//
		// create syntax tree node associated with production
		// declaration-statement: local-variable-declaration ';'

		//

		public declaration_statement declaration_statement_1 (local_variable_declaration p_local_variable_declaration, SyntaxTreeToken p_token)
		{
			declaration_statement p_declaration_statement_ref = new declaration_statement(p_local_variable_declaration, p_token);
			p_local_variable_declaration.parent = p_declaration_statement_ref;
			p_token.parent = p_declaration_statement_ref;
			Raise_declaration_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, declaration_statement.production_kind.g_declaration_statement_1, p_declaration_statement_ref);
			return p_declaration_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// declaration-statement: local-constant-declaration ';'

		//

		public declaration_statement declaration_statement_2 (local_constant_declaration p_local_constant_declaration, SyntaxTreeToken p_token)
		{
			declaration_statement p_declaration_statement_ref = new declaration_statement(p_local_constant_declaration, p_token);
			p_local_constant_declaration.parent = p_declaration_statement_ref;
			p_token.parent = p_declaration_statement_ref;
			Raise_declaration_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, declaration_statement.production_kind.g_declaration_statement_2, p_declaration_statement_ref);
			return p_declaration_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// declaration-statement: local-function-declaration

		//

		public declaration_statement declaration_statement_3 (local_function_declaration p_local_function_declaration)
		{
			declaration_statement p_declaration_statement_ref = new declaration_statement(p_local_function_declaration);
			p_local_function_declaration.parent = p_declaration_statement_ref;
			Raise_declaration_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, declaration_statement.production_kind.g_declaration_statement_3, p_declaration_statement_ref);
			return p_declaration_statement_ref;
		}
		#endregion
	};
}
