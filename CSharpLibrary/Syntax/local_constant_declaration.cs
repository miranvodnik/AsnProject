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
	// class associated with syntax rule local-constant-declaration
	//

	[DataContract]
	public class	local_constant_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-constant-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-constant-declaration
		{
			g_local_constant_declaration_1 = 1,	// const type constant-declarators

		};
		#endregion
		#region production markers associated with the syntax rule local-constant-declaration

		// markers associated with production: local-constant-declaration -> const type constant-declarators

		public enum production_marker_1 : ushort
		{
			m_type,
			m_constant_declarators,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-constant-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule local-constant-declaration

		//
		// Constructor associated with the following production(s)
		// local-constant-declaration -> const type constant-declarators

		//

		public local_constant_declaration (SyntaxTreeToken p_token, type p_type, constant_declarators p_constant_declarators) : base ((uint) ProductionID._local_constant_declaration_ID, (uint) production_kind.g_local_constant_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_const = p_token;
			children[1] = m_type = p_type;
			children[2] = m_constant_declarators = p_constant_declarators;
		}

		public local_constant_declaration () { }

		// Copy constructor

		public local_constant_declaration (local_constant_declaration p_local_constant_declaration) : base (p_local_constant_declaration.id, p_local_constant_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_constant_declaration.appInfo;
			switch ((production_kind) p_local_constant_declaration.kind)
			{
				case production_kind.g_local_constant_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_const = (p_local_constant_declaration.m_const != null) ? new SyntaxTreeToken (p_local_constant_declaration.m_const) : null) != null) m_const.parent = this;
					if ((children [1] = m_type = (p_local_constant_declaration.m_type != null) ? new type (p_local_constant_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_constant_declarators = (p_local_constant_declaration.m_constant_declarators != null) ? new constant_declarators (p_local_constant_declaration.m_constant_declarators) : null) != null) m_constant_declarators.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_constant_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_constant_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_const?.Dispose ();
			m_type?.Dispose ();
			m_constant_declarators?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-constant-declaration

		// Content changing function(s) associated with production(s) of syntax rule local-constant-declaration

		//
		// Content changing function associated with following production(s)
		// local-constant-declaration -> const type constant-declarators

		//

		public void change(SyntaxTreeToken p_token, type p_type, constant_declarators p_constant_declarators)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_constant_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_const = p_token;
			children [1] = m_type = p_type;
			children [2] = m_constant_declarators = p_constant_declarators;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-constant-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_const != null) && m_const.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_constant_declarators != null) && m_constant_declarators.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-constant-declaration

		//
		// emit production tree node associated with any production of syntax rule local-constant-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_local_constant_declaration_1:
					// emit syntax tree node associated with production
					// local-constant-declaration: const type constant-declarators

					s += m_const.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_constant_declarators.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule local-constant-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "local_constant_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_local_constant_declaration_1:
					// emit syntax tree node associated with production
					// local-constant-declaration: const type constant-declarators

					s += "const";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_constant_declarators.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-constant-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-constant-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			local_constant_declaration.production_kind kind = (local_constant_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case local_constant_declaration.production_kind.g_local_constant_declaration_1:
					// traverse syntax tree node associated with production
					// local-constant-declaration: const type constant-declarators

						m_const.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_constant_declarators.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_const?.reparent (this);
			m_type?.reparent (this);
			m_constant_declarators?.reparent (this);
		}

		//
		// initialize object associated with syntax rule local-constant-declaration
		//

		public void _init ()
		{
			m_const = null;
			m_type = null;
			m_constant_declarators = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-constant-declaration

		// counter of all nodes associated with syntax rule local-constant-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-constant-declaration
		[DataMember (Name = "m_const")] public SyntaxTreeToken m_const { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_constant_declarators")] public constant_declarators m_constant_declarators { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-constant-declaration

		// delegate function (callback) prototype associated with syntax rule local-constant-declaration
		public delegate bool local_constant_declaration_Callback (SyntaxTreeCallbackReason reason, local_constant_declaration.production_kind kind, local_constant_declaration p_local_constant_declaration);

		// event associated with syntax rule local-constant-declaration
		public event local_constant_declaration_Callback local_constant_declaration_Event;

		// event trigger associated with syntax rule local-constant-declaration
		public bool Raise_local_constant_declaration_Event (SyntaxTreeCallbackReason reason, local_constant_declaration.production_kind kind, local_constant_declaration p_local_constant_declaration)
		{
			bool? status = local_constant_declaration_Event?.Invoke (reason, kind, p_local_constant_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-constant-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule local-constant-declaration
		//

		public void Traverse (local_constant_declaration p_local_constant_declaration)
		{
			if (p_local_constant_declaration.isLocked())
				return;
			p_local_constant_declaration.dolock();
			local_constant_declaration.production_kind kind = (local_constant_declaration.production_kind) p_local_constant_declaration.kind;
			p_local_constant_declaration.turn_reset ();
			if (Raise_local_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_local_constant_declaration))
			switch (kind)
			{
				case local_constant_declaration.production_kind.g_local_constant_declaration_1:
					// traverse syntax tree node associated with production
					// local-constant-declaration: const type constant-declarators

					if (Raise_local_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_constant_declaration))
						Traverse (p_local_constant_declaration.m_type);
					p_local_constant_declaration.turn_inc ();
					if (Raise_local_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_constant_declaration))
						Traverse (p_local_constant_declaration.m_constant_declarators);
					p_local_constant_declaration.turn_inc ();
					Raise_local_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_constant_declaration);
				break;
			}
			Raise_local_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_local_constant_declaration);
			p_local_constant_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-constant-declaration
		//

		public void TraverseCommon (local_constant_declaration p_local_constant_declaration)
		{
			local_constant_declaration.production_kind kind = (local_constant_declaration.production_kind) p_local_constant_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_local_constant_declaration))
			switch (kind)
			{
				case local_constant_declaration.production_kind.g_local_constant_declaration_1:
					// traverse syntax tree node associated with production
					// local-constant-declaration: const type constant-declarators

						TraverseCommon (p_local_constant_declaration.m_const);
						TraverseCommon (p_local_constant_declaration.m_type);
						TraverseCommon (p_local_constant_declaration.m_constant_declarators);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_local_constant_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-constant-declaration

		//
		// create syntax tree node associated with production
		// local-constant-declaration: const type constant-declarators

		//

		public local_constant_declaration local_constant_declaration_1 (SyntaxTreeToken p_token, type p_type, constant_declarators p_constant_declarators)
		{
			local_constant_declaration p_local_constant_declaration_ref = new local_constant_declaration(p_token, p_type, p_constant_declarators);
			p_token.parent = p_local_constant_declaration_ref;
			p_type.parent = p_local_constant_declaration_ref;
			p_constant_declarators.parent = p_local_constant_declaration_ref;
			Raise_local_constant_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_constant_declaration.production_kind.g_local_constant_declaration_1, p_local_constant_declaration_ref);
			return p_local_constant_declaration_ref;
		}
		#endregion
	};
}
