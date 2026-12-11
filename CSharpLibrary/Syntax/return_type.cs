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
	// class associated with syntax rule return-type
	//

	[DataContract]
	public class	return_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule return-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule return-type
		{
			g_return_type_1 = 1,	// type

			g_return_type_2 = 2,	// void

		};
		#endregion
		#region production markers associated with the syntax rule return-type

		// markers associated with production: return-type -> type

		public enum production_marker_1 : ushort
		{
			m_type,
			final
		};

		// markers associated with production: return-type -> void

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule return-type

		// Constructor declaration(s) associated with production(s) of syntax rule return-type

		//
		// Constructor associated with the following production(s)
		// return-type -> type

		//

		public return_type (type p_type) : base ((uint) ProductionID._return_type_ID, (uint) production_kind.g_return_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type = p_type;
		}

		//
		// Constructor associated with the following production(s)
		// return-type -> void

		//

		public return_type (SyntaxTreeToken p_token) : base ((uint) ProductionID._return_type_ID, (uint) production_kind.g_return_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_void = p_token;
		}

		public return_type () { }

		// Copy constructor

		public return_type (return_type p_return_type) : base (p_return_type.id, p_return_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_return_type.appInfo;
			switch ((production_kind) p_return_type.kind)
			{
				case production_kind.g_return_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type = (p_return_type.m_type != null) ? new type (p_return_type.m_type) : null) != null) m_type.parent = this;
					break;
				case production_kind.g_return_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_void = (p_return_type.m_void != null) ? new SyntaxTreeToken (p_return_type.m_void) : null) != null) m_void.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "return_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new return_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type?.Dispose ();
			m_void?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule return-type

		// Content changing function(s) associated with production(s) of syntax rule return-type

		//
		// Content changing function associated with following production(s)
		// return-type -> type

		//

		public void change(type p_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_return_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type = p_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// return-type -> void

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_return_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_void = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule return-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_void != null) && m_void.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule return-type

		//
		// emit production tree node associated with any production of syntax rule return-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_return_type_1:
					// emit syntax tree node associated with production
					// return-type: type

					s += m_type.Emit (depth - 1);
				break;
				case production_kind.g_return_type_2:
					// emit syntax tree node associated with production
					// return-type: void

					s += m_void.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule return-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "return_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_return_type_1:
					// emit syntax tree node associated with production
					// return-type: type

					s += m_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_return_type_2:
					// emit syntax tree node associated with production
					// return-type: void

					s += "void";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule return-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule return-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			return_type.production_kind kind = (return_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case return_type.production_kind.g_return_type_1:
					// traverse syntax tree node associated with production
					// return-type: type

						m_type.Visit (visitor, appData);
				break;
				case return_type.production_kind.g_return_type_2:
					// traverse syntax tree node associated with production
					// return-type: void

						m_void.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type?.reparent (this);
			m_void?.reparent (this);
		}

		//
		// initialize object associated with syntax rule return-type
		//

		public void _init ()
		{
			m_type = null;
			m_void = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule return-type

		// counter of all nodes associated with syntax rule return-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule return-type
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_void")] public SyntaxTreeToken m_void { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule return-type

		// delegate function (callback) prototype associated with syntax rule return-type
		public delegate bool return_type_Callback (SyntaxTreeCallbackReason reason, return_type.production_kind kind, return_type p_return_type);

		// event associated with syntax rule return-type
		public event return_type_Callback return_type_Event;

		// event trigger associated with syntax rule return-type
		public bool Raise_return_type_Event (SyntaxTreeCallbackReason reason, return_type.production_kind kind, return_type p_return_type)
		{
			bool? status = return_type_Event?.Invoke (reason, kind, p_return_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule return-type
		//
		// traverse syntax tree node associated with any production of syntax rule return-type
		//

		public void Traverse (return_type p_return_type)
		{
			if (p_return_type.isLocked())
				return;
			p_return_type.dolock();
			return_type.production_kind kind = (return_type.production_kind) p_return_type.kind;
			p_return_type.turn_reset ();
			if (Raise_return_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_return_type))
			switch (kind)
			{
				case return_type.production_kind.g_return_type_1:
					// traverse syntax tree node associated with production
					// return-type: type

					if (Raise_return_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_return_type))
						Traverse (p_return_type.m_type);
					p_return_type.turn_inc ();
					Raise_return_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_return_type);
				break;
				case return_type.production_kind.g_return_type_2:
					// traverse syntax tree node associated with production
					// return-type: void

				break;
			}
			Raise_return_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_return_type);
			p_return_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule return-type
		//

		public void TraverseCommon (return_type p_return_type)
		{
			return_type.production_kind kind = (return_type.production_kind) p_return_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_return_type))
			switch (kind)
			{
				case return_type.production_kind.g_return_type_1:
					// traverse syntax tree node associated with production
					// return-type: type

						TraverseCommon (p_return_type.m_type);
				break;
				case return_type.production_kind.g_return_type_2:
					// traverse syntax tree node associated with production
					// return-type: void

						TraverseCommon (p_return_type.m_void);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_return_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule return-type

		//
		// create syntax tree node associated with production
		// return-type: type

		//

		public return_type return_type_1 (type p_type)
		{
			return_type p_return_type_ref = new return_type(p_type);
			p_type.parent = p_return_type_ref;
			Raise_return_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, return_type.production_kind.g_return_type_1, p_return_type_ref);
			return p_return_type_ref;
		}

		//
		// create syntax tree node associated with production
		// return-type: void

		//

		public return_type return_type_2 (SyntaxTreeToken p_token)
		{
			return_type p_return_type_ref = new return_type(p_token);
			p_token.parent = p_return_type_ref;
			Raise_return_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, return_type.production_kind.g_return_type_2, p_return_type_ref);
			return p_return_type_ref;
		}
		#endregion
	};
}
