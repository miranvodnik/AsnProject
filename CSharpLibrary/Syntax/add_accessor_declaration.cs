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
	// class associated with syntax rule add-accessor-declaration
	//

	[DataContract]
	public class	add_accessor_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule add-accessor-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule add-accessor-declaration
		{
			g_add_accessor_declaration_1 = 1,	// attributes-optional add block

			g_add_accessor_declaration_2 = 2,	// attributes-optional add '=>' expression ';'

		};
		#endregion
		#region production markers associated with the syntax rule add-accessor-declaration

		// markers associated with production: add-accessor-declaration -> attributes-optional add block

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_block,
			final
		};

		// markers associated with production: add-accessor-declaration -> attributes-optional add '=>' expression ';'

		public enum production_marker_2 : ushort
		{
			m_attributes_optional,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule add-accessor-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule add-accessor-declaration

		//
		// Constructor associated with the following production(s)
		// add-accessor-declaration -> attributes-optional add block

		//

		public add_accessor_declaration (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, block p_block) : base ((uint) ProductionID._add_accessor_declaration_ID, (uint) production_kind.g_add_accessor_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_add = p_token;
			children[2] = m_block = p_block;
		}

		//
		// Constructor associated with the following production(s)
		// add-accessor-declaration -> attributes-optional add '=>' expression ';'

		//

		public add_accessor_declaration (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._add_accessor_declaration_ID, (uint) production_kind.g_add_accessor_declaration_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_add = p_token;
			children[2] = m_lambda_op = p_token_1;
			children[3] = m_expression = p_expression;
			children[4] = m_semicolon = p_token_2;
		}

		public add_accessor_declaration () { }

		// Copy constructor

		public add_accessor_declaration (add_accessor_declaration p_add_accessor_declaration) : base (p_add_accessor_declaration.id, p_add_accessor_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_add_accessor_declaration.appInfo;
			switch ((production_kind) p_add_accessor_declaration.kind)
			{
				case production_kind.g_add_accessor_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_attributes_optional = (p_add_accessor_declaration.m_attributes_optional != null) ? new attributes_optional (p_add_accessor_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_add = (p_add_accessor_declaration.m_add != null) ? new SyntaxTreeToken (p_add_accessor_declaration.m_add) : null) != null) m_add.parent = this;
					if ((children [2] = m_block = (p_add_accessor_declaration.m_block != null) ? new block (p_add_accessor_declaration.m_block) : null) != null) m_block.parent = this;
					break;
				case production_kind.g_add_accessor_declaration_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_attributes_optional = (p_add_accessor_declaration.m_attributes_optional != null) ? new attributes_optional (p_add_accessor_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_add = (p_add_accessor_declaration.m_add != null) ? new SyntaxTreeToken (p_add_accessor_declaration.m_add) : null) != null) m_add.parent = this;
					if ((children [2] = m_lambda_op = (p_add_accessor_declaration.m_lambda_op != null) ? new SyntaxTreeToken (p_add_accessor_declaration.m_lambda_op) : null) != null) m_lambda_op.parent = this;
					if ((children [3] = m_expression = (p_add_accessor_declaration.m_expression != null) ? new expression (p_add_accessor_declaration.m_expression) : null) != null) m_expression.parent = this;
					if ((children [4] = m_semicolon = (p_add_accessor_declaration.m_semicolon != null) ? new SyntaxTreeToken (p_add_accessor_declaration.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "add_accessor_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new add_accessor_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_add?.Dispose ();
			m_block?.Dispose ();
			m_lambda_op?.Dispose ();
			m_expression?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule add-accessor-declaration

		// Content changing function(s) associated with production(s) of syntax rule add-accessor-declaration

		//
		// Content changing function associated with following production(s)
		// add-accessor-declaration -> attributes-optional add block

		//

		public void change(attributes_optional p_attributes_optional, SyntaxTreeToken p_token, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_add_accessor_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_add = p_token;
			children [2] = m_block = p_block;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// add-accessor-declaration -> attributes-optional add '=>' expression ';'

		//

		public void change(attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_add_accessor_declaration_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_add = p_token;
			children [2] = m_lambda_op = p_token_1;
			children [3] = m_expression = p_expression;
			children [4] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule add-accessor-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_add != null) && m_add.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				(m_lambda_op != null) && m_lambda_op.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule add-accessor-declaration

		//
		// emit production tree node associated with any production of syntax rule add-accessor-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_add_accessor_declaration_1:
					// emit syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add block

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_add.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
				case production_kind.g_add_accessor_declaration_2:
					// emit syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add '=>' expression ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_add.Emit (depth - 1);
					s += " ";
					s += m_lambda_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule add-accessor-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "add_accessor_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_add_accessor_declaration_1:
					// emit syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add block

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "add";
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_add_accessor_declaration_2:
					// emit syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add '=>' expression ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "add";
					s += ' ';
					s += "lambda_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule add-accessor-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule add-accessor-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			add_accessor_declaration.production_kind kind = (add_accessor_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case add_accessor_declaration.production_kind.g_add_accessor_declaration_1:
					// traverse syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add block

						m_attributes_optional.Visit (visitor, appData);
						m_add.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
				break;
				case add_accessor_declaration.production_kind.g_add_accessor_declaration_2:
					// traverse syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add '=>' expression ';'

						m_attributes_optional.Visit (visitor, appData);
						m_add.Visit (visitor, appData);
						m_lambda_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_add?.reparent (this);
			m_block?.reparent (this);
			m_lambda_op?.reparent (this);
			m_expression?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule add-accessor-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_add = null;
			m_block = null;
			m_lambda_op = null;
			m_expression = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule add-accessor-declaration

		// counter of all nodes associated with syntax rule add-accessor-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule add-accessor-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_add")] public SyntaxTreeToken m_add { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		[DataMember (Name = "m_lambda_op")] public SyntaxTreeToken m_lambda_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule add-accessor-declaration

		// delegate function (callback) prototype associated with syntax rule add-accessor-declaration
		public delegate bool add_accessor_declaration_Callback (SyntaxTreeCallbackReason reason, add_accessor_declaration.production_kind kind, add_accessor_declaration p_add_accessor_declaration);

		// event associated with syntax rule add-accessor-declaration
		public event add_accessor_declaration_Callback add_accessor_declaration_Event;

		// event trigger associated with syntax rule add-accessor-declaration
		public bool Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason reason, add_accessor_declaration.production_kind kind, add_accessor_declaration p_add_accessor_declaration)
		{
			bool? status = add_accessor_declaration_Event?.Invoke (reason, kind, p_add_accessor_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule add-accessor-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule add-accessor-declaration
		//

		public void Traverse (add_accessor_declaration p_add_accessor_declaration)
		{
			if (p_add_accessor_declaration.isLocked())
				return;
			p_add_accessor_declaration.dolock();
			add_accessor_declaration.production_kind kind = (add_accessor_declaration.production_kind) p_add_accessor_declaration.kind;
			p_add_accessor_declaration.turn_reset ();
			if (Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_add_accessor_declaration))
			switch (kind)
			{
				case add_accessor_declaration.production_kind.g_add_accessor_declaration_1:
					// traverse syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add block

					if (Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_add_accessor_declaration))
						Traverse (p_add_accessor_declaration.m_attributes_optional);
					p_add_accessor_declaration.turn_inc ();
					if (Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_add_accessor_declaration))
						Traverse (p_add_accessor_declaration.m_block);
					p_add_accessor_declaration.turn_inc ();
					Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_add_accessor_declaration);
				break;
				case add_accessor_declaration.production_kind.g_add_accessor_declaration_2:
					// traverse syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add '=>' expression ';'

					if (Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_add_accessor_declaration))
						Traverse (p_add_accessor_declaration.m_attributes_optional);
					p_add_accessor_declaration.turn_inc ();
					if (Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_add_accessor_declaration))
						Traverse (p_add_accessor_declaration.m_expression);
					p_add_accessor_declaration.turn_inc ();
					Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_add_accessor_declaration);
				break;
			}
			Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_add_accessor_declaration);
			p_add_accessor_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule add-accessor-declaration
		//

		public void TraverseCommon (add_accessor_declaration p_add_accessor_declaration)
		{
			add_accessor_declaration.production_kind kind = (add_accessor_declaration.production_kind) p_add_accessor_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_add_accessor_declaration))
			switch (kind)
			{
				case add_accessor_declaration.production_kind.g_add_accessor_declaration_1:
					// traverse syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add block

						TraverseCommon (p_add_accessor_declaration.m_attributes_optional);
						TraverseCommon (p_add_accessor_declaration.m_add);
						TraverseCommon (p_add_accessor_declaration.m_block);
				break;
				case add_accessor_declaration.production_kind.g_add_accessor_declaration_2:
					// traverse syntax tree node associated with production
					// add-accessor-declaration: attributes-optional add '=>' expression ';'

						TraverseCommon (p_add_accessor_declaration.m_attributes_optional);
						TraverseCommon (p_add_accessor_declaration.m_add);
						TraverseCommon (p_add_accessor_declaration.m_lambda_op);
						TraverseCommon (p_add_accessor_declaration.m_expression);
						TraverseCommon (p_add_accessor_declaration.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_add_accessor_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule add-accessor-declaration

		//
		// create syntax tree node associated with production
		// add-accessor-declaration: attributes-optional add block

		//

		public add_accessor_declaration add_accessor_declaration_1 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, block p_block)
		{
			add_accessor_declaration p_add_accessor_declaration_ref = new add_accessor_declaration(p_attributes_optional, p_token, p_block);
			p_attributes_optional.parent = p_add_accessor_declaration_ref;
			p_token.parent = p_add_accessor_declaration_ref;
			p_block.parent = p_add_accessor_declaration_ref;
			Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, add_accessor_declaration.production_kind.g_add_accessor_declaration_1, p_add_accessor_declaration_ref);
			return p_add_accessor_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// add-accessor-declaration: attributes-optional add '=>' expression ';'

		//

		public add_accessor_declaration add_accessor_declaration_2 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			add_accessor_declaration p_add_accessor_declaration_ref = new add_accessor_declaration(p_attributes_optional, p_token, p_token_1, p_expression, p_token_2);
			p_attributes_optional.parent = p_add_accessor_declaration_ref;
			p_token.parent = p_add_accessor_declaration_ref;
			p_token_1.parent = p_add_accessor_declaration_ref;
			p_expression.parent = p_add_accessor_declaration_ref;
			p_token_2.parent = p_add_accessor_declaration_ref;
			Raise_add_accessor_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, add_accessor_declaration.production_kind.g_add_accessor_declaration_2, p_add_accessor_declaration_ref);
			return p_add_accessor_declaration_ref;
		}
		#endregion
	};
}
