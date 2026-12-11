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
	// class associated with syntax rule anonymous-function-parameter-modifier
	//

	[DataContract]
	public class	anonymous_function_parameter_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule anonymous-function-parameter-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule anonymous-function-parameter-modifier
		{
			g_anonymous_function_parameter_modifier_1 = 1,	// ref

			g_anonymous_function_parameter_modifier_2 = 2,	// out

			g_anonymous_function_parameter_modifier_3 = 3,	// in

		};
		#endregion
		#region production markers associated with the syntax rule anonymous-function-parameter-modifier

		// markers associated with production: anonymous-function-parameter-modifier -> ref

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: anonymous-function-parameter-modifier -> out

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: anonymous-function-parameter-modifier -> in

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule anonymous-function-parameter-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule anonymous-function-parameter-modifier

		//
		// Constructor associated with the following production(s)
		// anonymous-function-parameter-modifier -> ref

		// anonymous-function-parameter-modifier -> out

		// anonymous-function-parameter-modifier -> in

		//

		public anonymous_function_parameter_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._anonymous_function_parameter_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_anonymous_function_parameter_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ref = p_token;
				break;
			case production_kind.g_anonymous_function_parameter_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_out = p_token;
				break;
			case production_kind.g_anonymous_function_parameter_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_in = p_token;
				break;
			default:
				{
					string[] args = new string[] { "anonymous_function_parameter_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public anonymous_function_parameter_modifier () { }

		// Copy constructor

		public anonymous_function_parameter_modifier (anonymous_function_parameter_modifier p_anonymous_function_parameter_modifier) : base (p_anonymous_function_parameter_modifier.id, p_anonymous_function_parameter_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_anonymous_function_parameter_modifier.appInfo;
			switch ((production_kind) p_anonymous_function_parameter_modifier.kind)
			{
				case production_kind.g_anonymous_function_parameter_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ref = (p_anonymous_function_parameter_modifier.m_ref != null) ? new SyntaxTreeToken (p_anonymous_function_parameter_modifier.m_ref) : null) != null) m_ref.parent = this;
					break;
				case production_kind.g_anonymous_function_parameter_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_out = (p_anonymous_function_parameter_modifier.m_out != null) ? new SyntaxTreeToken (p_anonymous_function_parameter_modifier.m_out) : null) != null) m_out.parent = this;
					break;
				case production_kind.g_anonymous_function_parameter_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_in = (p_anonymous_function_parameter_modifier.m_in != null) ? new SyntaxTreeToken (p_anonymous_function_parameter_modifier.m_in) : null) != null) m_in.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "anonymous_function_parameter_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new anonymous_function_parameter_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ref?.Dispose ();
			m_out?.Dispose ();
			m_in?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule anonymous-function-parameter-modifier

		// Content changing function(s) associated with production(s) of syntax rule anonymous-function-parameter-modifier

		//
		// Content changing function associated with following production(s)
		// anonymous-function-parameter-modifier -> ref

		// anonymous-function-parameter-modifier -> out

		// anonymous-function-parameter-modifier -> in

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_anonymous_function_parameter_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ref = p_token;
				break;
			case production_kind.g_anonymous_function_parameter_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_out = p_token;
				break;
			case production_kind.g_anonymous_function_parameter_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_in = p_token;
				break;
			default:
				{
					string[] args = new string[] { "anonymous_function_parameter_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule anonymous-function-parameter-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				(m_out != null) && m_out.checkInclusion (element) ||
				(m_in != null) && m_in.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule anonymous-function-parameter-modifier

		//
		// emit production tree node associated with any production of syntax rule anonymous-function-parameter-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_anonymous_function_parameter_modifier_1:
					// emit syntax tree node associated with production
					// anonymous-function-parameter-modifier: ref

					s += m_ref.Emit (depth - 1);
				break;
				case production_kind.g_anonymous_function_parameter_modifier_2:
					// emit syntax tree node associated with production
					// anonymous-function-parameter-modifier: out

					s += m_out.Emit (depth - 1);
				break;
				case production_kind.g_anonymous_function_parameter_modifier_3:
					// emit syntax tree node associated with production
					// anonymous-function-parameter-modifier: in

					s += m_in.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule anonymous-function-parameter-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "anonymous_function_parameter_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_anonymous_function_parameter_modifier_1:
					// emit syntax tree node associated with production
					// anonymous-function-parameter-modifier: ref

					s += "ref";
				break;
				case production_kind.g_anonymous_function_parameter_modifier_2:
					// emit syntax tree node associated with production
					// anonymous-function-parameter-modifier: out

					s += "out";
				break;
				case production_kind.g_anonymous_function_parameter_modifier_3:
					// emit syntax tree node associated with production
					// anonymous-function-parameter-modifier: in

					s += "in";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule anonymous-function-parameter-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-parameter-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			anonymous_function_parameter_modifier.production_kind kind = (anonymous_function_parameter_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_1:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: ref

						m_ref.Visit (visitor, appData);
				break;
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_2:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: out

						m_out.Visit (visitor, appData);
				break;
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_3:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: in

						m_in.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ref?.reparent (this);
			m_out?.reparent (this);
			m_in?.reparent (this);
		}

		//
		// initialize object associated with syntax rule anonymous-function-parameter-modifier
		//

		public void _init ()
		{
			m_ref = null;
			m_out = null;
			m_in = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule anonymous-function-parameter-modifier

		// counter of all nodes associated with syntax rule anonymous-function-parameter-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule anonymous-function-parameter-modifier
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		[DataMember (Name = "m_out")] public SyntaxTreeToken m_out { get; private set; }
		[DataMember (Name = "m_in")] public SyntaxTreeToken m_in { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule anonymous-function-parameter-modifier

		// delegate function (callback) prototype associated with syntax rule anonymous-function-parameter-modifier
		public delegate bool anonymous_function_parameter_modifier_Callback (SyntaxTreeCallbackReason reason, anonymous_function_parameter_modifier.production_kind kind, anonymous_function_parameter_modifier p_anonymous_function_parameter_modifier);

		// event associated with syntax rule anonymous-function-parameter-modifier
		public event anonymous_function_parameter_modifier_Callback anonymous_function_parameter_modifier_Event;

		// event trigger associated with syntax rule anonymous-function-parameter-modifier
		public bool Raise_anonymous_function_parameter_modifier_Event (SyntaxTreeCallbackReason reason, anonymous_function_parameter_modifier.production_kind kind, anonymous_function_parameter_modifier p_anonymous_function_parameter_modifier)
		{
			bool? status = anonymous_function_parameter_modifier_Event?.Invoke (reason, kind, p_anonymous_function_parameter_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule anonymous-function-parameter-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-parameter-modifier
		//

		public void Traverse (anonymous_function_parameter_modifier p_anonymous_function_parameter_modifier)
		{
			if (p_anonymous_function_parameter_modifier.isLocked())
				return;
			p_anonymous_function_parameter_modifier.dolock();
			anonymous_function_parameter_modifier.production_kind kind = (anonymous_function_parameter_modifier.production_kind) p_anonymous_function_parameter_modifier.kind;
			p_anonymous_function_parameter_modifier.turn_reset ();
			if (Raise_anonymous_function_parameter_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_anonymous_function_parameter_modifier))
			switch (kind)
			{
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_1:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: ref

				break;
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_2:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: out

				break;
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_3:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: in

				break;
			}
			Raise_anonymous_function_parameter_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_anonymous_function_parameter_modifier);
			p_anonymous_function_parameter_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-parameter-modifier
		//

		public void TraverseCommon (anonymous_function_parameter_modifier p_anonymous_function_parameter_modifier)
		{
			anonymous_function_parameter_modifier.production_kind kind = (anonymous_function_parameter_modifier.production_kind) p_anonymous_function_parameter_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_anonymous_function_parameter_modifier))
			switch (kind)
			{
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_1:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: ref

						TraverseCommon (p_anonymous_function_parameter_modifier.m_ref);
				break;
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_2:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: out

						TraverseCommon (p_anonymous_function_parameter_modifier.m_out);
				break;
				case anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_3:
					// traverse syntax tree node associated with production
					// anonymous-function-parameter-modifier: in

						TraverseCommon (p_anonymous_function_parameter_modifier.m_in);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_anonymous_function_parameter_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule anonymous-function-parameter-modifier

		//
		// create syntax tree node associated with production
		// anonymous-function-parameter-modifier: ref

		//

		public anonymous_function_parameter_modifier anonymous_function_parameter_modifier_1 (SyntaxTreeToken p_token)
		{
			anonymous_function_parameter_modifier p_anonymous_function_parameter_modifier_ref = new anonymous_function_parameter_modifier(p_token, 1);
			p_token.parent = p_anonymous_function_parameter_modifier_ref;
			Raise_anonymous_function_parameter_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_1, p_anonymous_function_parameter_modifier_ref);
			return p_anonymous_function_parameter_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// anonymous-function-parameter-modifier: out

		//

		public anonymous_function_parameter_modifier anonymous_function_parameter_modifier_2 (SyntaxTreeToken p_token)
		{
			anonymous_function_parameter_modifier p_anonymous_function_parameter_modifier_ref = new anonymous_function_parameter_modifier(p_token, 2);
			p_token.parent = p_anonymous_function_parameter_modifier_ref;
			Raise_anonymous_function_parameter_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_2, p_anonymous_function_parameter_modifier_ref);
			return p_anonymous_function_parameter_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// anonymous-function-parameter-modifier: in

		//

		public anonymous_function_parameter_modifier anonymous_function_parameter_modifier_3 (SyntaxTreeToken p_token)
		{
			anonymous_function_parameter_modifier p_anonymous_function_parameter_modifier_ref = new anonymous_function_parameter_modifier(p_token, 3);
			p_token.parent = p_anonymous_function_parameter_modifier_ref;
			Raise_anonymous_function_parameter_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_parameter_modifier.production_kind.g_anonymous_function_parameter_modifier_3, p_anonymous_function_parameter_modifier_ref);
			return p_anonymous_function_parameter_modifier_ref;
		}
		#endregion
	};
}
