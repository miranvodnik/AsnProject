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
	// class associated with syntax rule nullable-value-type
	//

	[DataContract]
	public class	nullable_value_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule nullable-value-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule nullable-value-type
		{
			g_nullable_value_type_1 = 1,	// non-nullable-value-type '?'

		};
		#endregion
		#region production markers associated with the syntax rule nullable-value-type

		// markers associated with production: nullable-value-type -> non-nullable-value-type '?'

		public enum production_marker_1 : ushort
		{
			m_non_nullable_value_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule nullable-value-type

		// Constructor declaration(s) associated with production(s) of syntax rule nullable-value-type

		//
		// Constructor associated with the following production(s)
		// nullable-value-type -> non-nullable-value-type '?'

		//

		public nullable_value_type (non_nullable_value_type p_non_nullable_value_type, SyntaxTreeToken p_token) : base ((uint) ProductionID._nullable_value_type_ID, (uint) production_kind.g_nullable_value_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_non_nullable_value_type = p_non_nullable_value_type;
			children[1] = m_aif_op = p_token;
		}

		public nullable_value_type () { }

		// Copy constructor

		public nullable_value_type (nullable_value_type p_nullable_value_type) : base (p_nullable_value_type.id, p_nullable_value_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_nullable_value_type.appInfo;
			switch ((production_kind) p_nullable_value_type.kind)
			{
				case production_kind.g_nullable_value_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_non_nullable_value_type = (p_nullable_value_type.m_non_nullable_value_type != null) ? new non_nullable_value_type (p_nullable_value_type.m_non_nullable_value_type) : null) != null) m_non_nullable_value_type.parent = this;
					if ((children [1] = m_aif_op = (p_nullable_value_type.m_aif_op != null) ? new SyntaxTreeToken (p_nullable_value_type.m_aif_op) : null) != null) m_aif_op.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "nullable_value_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new nullable_value_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_non_nullable_value_type?.Dispose ();
			m_aif_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule nullable-value-type

		// Content changing function(s) associated with production(s) of syntax rule nullable-value-type

		//
		// Content changing function associated with following production(s)
		// nullable-value-type -> non-nullable-value-type '?'

		//

		public void change(non_nullable_value_type p_non_nullable_value_type, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_nullable_value_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_non_nullable_value_type = p_non_nullable_value_type;
			children [1] = m_aif_op = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule nullable-value-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_non_nullable_value_type != null) && m_non_nullable_value_type.checkInclusion (element) ||
				(m_aif_op != null) && m_aif_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule nullable-value-type

		//
		// emit production tree node associated with any production of syntax rule nullable-value-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_nullable_value_type_1:
					// emit syntax tree node associated with production
					// nullable-value-type: non-nullable-value-type '?'

					s += m_non_nullable_value_type.Emit (depth - 1);
					s += " ";
					s += m_aif_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule nullable-value-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "nullable_value_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_nullable_value_type_1:
					// emit syntax tree node associated with production
					// nullable-value-type: non-nullable-value-type '?'

					s += m_non_nullable_value_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "aif_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule nullable-value-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule nullable-value-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			nullable_value_type.production_kind kind = (nullable_value_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case nullable_value_type.production_kind.g_nullable_value_type_1:
					// traverse syntax tree node associated with production
					// nullable-value-type: non-nullable-value-type '?'

						m_non_nullable_value_type.Visit (visitor, appData);
						m_aif_op.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_non_nullable_value_type?.reparent (this);
			m_aif_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule nullable-value-type
		//

		public void _init ()
		{
			m_non_nullable_value_type = null;
			m_aif_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule nullable-value-type

		// counter of all nodes associated with syntax rule nullable-value-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule nullable-value-type
		[DataMember (Name = "m_non_nullable_value_type")] public non_nullable_value_type m_non_nullable_value_type { get; private set; }
		[DataMember (Name = "m_aif_op")] public SyntaxTreeToken m_aif_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule nullable-value-type

		// delegate function (callback) prototype associated with syntax rule nullable-value-type
		public delegate bool nullable_value_type_Callback (SyntaxTreeCallbackReason reason, nullable_value_type.production_kind kind, nullable_value_type p_nullable_value_type);

		// event associated with syntax rule nullable-value-type
		public event nullable_value_type_Callback nullable_value_type_Event;

		// event trigger associated with syntax rule nullable-value-type
		public bool Raise_nullable_value_type_Event (SyntaxTreeCallbackReason reason, nullable_value_type.production_kind kind, nullable_value_type p_nullable_value_type)
		{
			bool? status = nullable_value_type_Event?.Invoke (reason, kind, p_nullable_value_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule nullable-value-type
		//
		// traverse syntax tree node associated with any production of syntax rule nullable-value-type
		//

		public void Traverse (nullable_value_type p_nullable_value_type)
		{
			if (p_nullable_value_type.isLocked())
				return;
			p_nullable_value_type.dolock();
			nullable_value_type.production_kind kind = (nullable_value_type.production_kind) p_nullable_value_type.kind;
			p_nullable_value_type.turn_reset ();
			if (Raise_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_nullable_value_type))
			switch (kind)
			{
				case nullable_value_type.production_kind.g_nullable_value_type_1:
					// traverse syntax tree node associated with production
					// nullable-value-type: non-nullable-value-type '?'

					if (Raise_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_nullable_value_type))
						Traverse (p_nullable_value_type.m_non_nullable_value_type);
					p_nullable_value_type.turn_inc ();
					Raise_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_nullable_value_type);
				break;
			}
			Raise_nullable_value_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_nullable_value_type);
			p_nullable_value_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule nullable-value-type
		//

		public void TraverseCommon (nullable_value_type p_nullable_value_type)
		{
			nullable_value_type.production_kind kind = (nullable_value_type.production_kind) p_nullable_value_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_nullable_value_type))
			switch (kind)
			{
				case nullable_value_type.production_kind.g_nullable_value_type_1:
					// traverse syntax tree node associated with production
					// nullable-value-type: non-nullable-value-type '?'

						TraverseCommon (p_nullable_value_type.m_non_nullable_value_type);
						TraverseCommon (p_nullable_value_type.m_aif_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_nullable_value_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule nullable-value-type

		//
		// create syntax tree node associated with production
		// nullable-value-type: non-nullable-value-type '?'

		//

		public nullable_value_type nullable_value_type_1 (non_nullable_value_type p_non_nullable_value_type, SyntaxTreeToken p_token)
		{
			nullable_value_type p_nullable_value_type_ref = new nullable_value_type(p_non_nullable_value_type, p_token);
			p_non_nullable_value_type.parent = p_nullable_value_type_ref;
			p_token.parent = p_nullable_value_type_ref;
			Raise_nullable_value_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, nullable_value_type.production_kind.g_nullable_value_type_1, p_nullable_value_type_ref);
			return p_nullable_value_type_ref;
		}
		#endregion
	};
}
