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
	// class associated with syntax rule local-variable-type
	//

	[DataContract]
	public class	local_variable_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-variable-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-variable-type
		{
			g_local_variable_type_1 = 1,	// type

			g_local_variable_type_2 = 2,	// var

		};
		#endregion
		#region production markers associated with the syntax rule local-variable-type

		// markers associated with production: local-variable-type -> type

		public enum production_marker_1 : ushort
		{
			m_type,
			final
		};

		// markers associated with production: local-variable-type -> var

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-variable-type

		// Constructor declaration(s) associated with production(s) of syntax rule local-variable-type

		//
		// Constructor associated with the following production(s)
		// local-variable-type -> type

		//

		public local_variable_type (type p_type) : base ((uint) ProductionID._local_variable_type_ID, (uint) production_kind.g_local_variable_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type = p_type;
		}

		//
		// Constructor associated with the following production(s)
		// local-variable-type -> var

		//

		public local_variable_type (SyntaxTreeToken p_token) : base ((uint) ProductionID._local_variable_type_ID, (uint) production_kind.g_local_variable_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_var = p_token;
		}

		public local_variable_type () { }

		// Copy constructor

		public local_variable_type (local_variable_type p_local_variable_type) : base (p_local_variable_type.id, p_local_variable_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_variable_type.appInfo;
			switch ((production_kind) p_local_variable_type.kind)
			{
				case production_kind.g_local_variable_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type = (p_local_variable_type.m_type != null) ? new type (p_local_variable_type.m_type) : null) != null) m_type.parent = this;
					break;
				case production_kind.g_local_variable_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_var = (p_local_variable_type.m_var != null) ? new SyntaxTreeToken (p_local_variable_type.m_var) : null) != null) m_var.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_variable_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_variable_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type?.Dispose ();
			m_var?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-variable-type

		// Content changing function(s) associated with production(s) of syntax rule local-variable-type

		//
		// Content changing function associated with following production(s)
		// local-variable-type -> type

		//

		public void change(type p_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_variable_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type = p_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// local-variable-type -> var

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_variable_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_var = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-variable-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_var != null) && m_var.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-variable-type

		//
		// emit production tree node associated with any production of syntax rule local-variable-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_local_variable_type_1:
					// emit syntax tree node associated with production
					// local-variable-type: type

					s += m_type.Emit (depth - 1);
				break;
				case production_kind.g_local_variable_type_2:
					// emit syntax tree node associated with production
					// local-variable-type: var

					s += m_var.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule local-variable-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "local_variable_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_local_variable_type_1:
					// emit syntax tree node associated with production
					// local-variable-type: type

					s += m_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_local_variable_type_2:
					// emit syntax tree node associated with production
					// local-variable-type: var

					s += "var";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-variable-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			local_variable_type.production_kind kind = (local_variable_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case local_variable_type.production_kind.g_local_variable_type_1:
					// traverse syntax tree node associated with production
					// local-variable-type: type

						m_type.Visit (visitor, appData);
				break;
				case local_variable_type.production_kind.g_local_variable_type_2:
					// traverse syntax tree node associated with production
					// local-variable-type: var

						m_var.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type?.reparent (this);
			m_var?.reparent (this);
		}

		//
		// initialize object associated with syntax rule local-variable-type
		//

		public void _init ()
		{
			m_type = null;
			m_var = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-variable-type

		// counter of all nodes associated with syntax rule local-variable-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-variable-type
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_var")] public SyntaxTreeToken m_var { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-variable-type

		// delegate function (callback) prototype associated with syntax rule local-variable-type
		public delegate bool local_variable_type_Callback (SyntaxTreeCallbackReason reason, local_variable_type.production_kind kind, local_variable_type p_local_variable_type);

		// event associated with syntax rule local-variable-type
		public event local_variable_type_Callback local_variable_type_Event;

		// event trigger associated with syntax rule local-variable-type
		public bool Raise_local_variable_type_Event (SyntaxTreeCallbackReason reason, local_variable_type.production_kind kind, local_variable_type p_local_variable_type)
		{
			bool? status = local_variable_type_Event?.Invoke (reason, kind, p_local_variable_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-variable-type
		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-type
		//

		public void Traverse (local_variable_type p_local_variable_type)
		{
			if (p_local_variable_type.isLocked())
				return;
			p_local_variable_type.dolock();
			local_variable_type.production_kind kind = (local_variable_type.production_kind) p_local_variable_type.kind;
			p_local_variable_type.turn_reset ();
			if (Raise_local_variable_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_local_variable_type))
			switch (kind)
			{
				case local_variable_type.production_kind.g_local_variable_type_1:
					// traverse syntax tree node associated with production
					// local-variable-type: type

					if (Raise_local_variable_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_type))
						Traverse (p_local_variable_type.m_type);
					p_local_variable_type.turn_inc ();
					Raise_local_variable_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_type);
				break;
				case local_variable_type.production_kind.g_local_variable_type_2:
					// traverse syntax tree node associated with production
					// local-variable-type: var

				break;
			}
			Raise_local_variable_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_local_variable_type);
			p_local_variable_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-type
		//

		public void TraverseCommon (local_variable_type p_local_variable_type)
		{
			local_variable_type.production_kind kind = (local_variable_type.production_kind) p_local_variable_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_local_variable_type))
			switch (kind)
			{
				case local_variable_type.production_kind.g_local_variable_type_1:
					// traverse syntax tree node associated with production
					// local-variable-type: type

						TraverseCommon (p_local_variable_type.m_type);
				break;
				case local_variable_type.production_kind.g_local_variable_type_2:
					// traverse syntax tree node associated with production
					// local-variable-type: var

						TraverseCommon (p_local_variable_type.m_var);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_local_variable_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-variable-type

		//
		// create syntax tree node associated with production
		// local-variable-type: type

		//

		public local_variable_type local_variable_type_1 (type p_type)
		{
			local_variable_type p_local_variable_type_ref = new local_variable_type(p_type);
			p_type.parent = p_local_variable_type_ref;
			Raise_local_variable_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_variable_type.production_kind.g_local_variable_type_1, p_local_variable_type_ref);
			return p_local_variable_type_ref;
		}

		//
		// create syntax tree node associated with production
		// local-variable-type: var

		//

		public local_variable_type local_variable_type_2 (SyntaxTreeToken p_token)
		{
			local_variable_type p_local_variable_type_ref = new local_variable_type(p_token);
			p_token.parent = p_local_variable_type_ref;
			Raise_local_variable_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_variable_type.production_kind.g_local_variable_type_2, p_local_variable_type_ref);
			return p_local_variable_type_ref;
		}
		#endregion
	};
}
